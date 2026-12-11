// Guardar en Assets/Editor/. Requiere el paquete "2D Sprite".
// Uso: seleccionar un *_spritesheet.png y pulsar Tools > Crear animaciones desde spritesheet.
// El *_duraciones.txt debe estar en la misma carpeta.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class ImportarAnimaciones
{
    const int Celda = 128, Columnas = 8;
    const float Fps = 12f;

    [MenuItem("Tools/Crear animaciones desde spritesheet")]
    static void Crear()
    {
        string png = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (!png.EndsWith("_spritesheet.png"))
        {
            Debug.LogError("Selecciona primero un archivo *_spritesheet.png");
            return;
        }
        string nombre = Path.GetFileName(png).Replace("_spritesheet.png", "");
        string txt = png.Replace("_spritesheet.png", "_duraciones.txt");
        if (!File.Exists(txt))
        {
            Debug.LogError("No encuentro " + txt);
            return;
        }

        // Cada línea de datos: [tramo;]celda;duracion
        var filas = new List<(string tramo, int celda, int duracion)>();
        foreach (string linea in File.ReadAllLines(txt))
        {
            string[] p = linea.Trim().Split(';');
            if (p.Length < 2 || !int.TryParse(p[p.Length - 2], out int celda)) continue;
            filas.Add((p.Length == 3 ? p[0] : "completa", celda, int.Parse(p[p.Length - 1])));
        }

        Cortar(png, nombre, filas.Max(f => f.celda) + 1);

        var sprites = AssetDatabase.LoadAllAssetsAtPath(png).OfType<Sprite>()
                                   .ToDictionary(s => s.name);
        string carpeta = Path.GetDirectoryName(png).Replace('\\', '/');

        foreach (var tramo in filas.GroupBy(f => f.tramo))
        {
            var claves = new List<ObjectReferenceKeyframe>();
            int t = 0;
            foreach (var f in tramo)
            {
                claves.Add(new ObjectReferenceKeyframe { time = t / Fps, value = sprites[nombre + "_" + f.celda] });
                t += f.duracion;
            }
            // Clave final para que el último dibujo dure lo que le toca
            claves.Add(new ObjectReferenceKeyframe { time = (t - 1) / Fps, value = claves[claves.Count - 1].value });

            var clip = new AnimationClip { frameRate = Fps };
            var enlace = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, enlace, claves.ToArray());

            var ajustes = AnimationUtility.GetAnimationClipSettings(clip);
            ajustes.loopTime = tramo.Key == "bucle" || tramo.Key == "completa";
            AnimationUtility.SetAnimationClipSettings(clip, ajustes);

            string sufijo = tramo.Key == "completa" ? "" : "_" + tramo.Key;
            AssetDatabase.CreateAsset(clip, $"{carpeta}/{nombre}{sufijo}.anim");
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Animaciones creadas en " + carpeta);
    }

    static void Cortar(string png, string nombre, int total)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(png);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Multiple;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = false;
        imp.maxTextureSize = 4096;
        imp.spritePixelsPerUnit = 32;
        imp.SaveAndReimport();

        var fabrica = new SpriteDataProviderFactories();
        fabrica.Init();
        var datos = fabrica.GetSpriteEditorDataProviderFromObject(imp);
        datos.InitSpriteEditorDataProvider();

        int altura = Mathf.CeilToInt(total / (float)Columnas) * Celda;
        var rects = new SpriteRect[total];
        for (int i = 0; i < total; i++)
        {
            rects[i] = new SpriteRect
            {
                name = nombre + "_" + i,
                spriteID = GUID.Generate(),
                rect = new Rect(i % Columnas * Celda, altura - (i / Columnas + 1) * Celda, Celda, Celda),
                alignment = SpriteAlignment.BottomCenter,
                pivot = new Vector2(0.5f, 0f)
            };
        }
        datos.SetSpriteRects(rects);
        datos.GetDataProvider<ISpriteNameFileIdDataProvider>()
             .SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)).ToList());
        datos.Apply();
        imp.SaveAndReimport();
    }
}
