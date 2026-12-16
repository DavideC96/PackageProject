// -----------------------------------------------------------------------------
// La finestra delle palette: Tools > Davide Indie Toolkit > Prefab Palette.
//
// In alto scegli la palette (il tema), sotto vedi una griglia con l'anteprima
// di ogni prefab. Un clic su un'anteprima mette il prefab nella scena, al
// punto (0, 0, 0). Ctrl+Z lo toglie.
// -----------------------------------------------------------------------------

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Calzavaradavide83.DavideIndieToolkit.Editor
{
    /// <summary>
    /// Finestra che mostra le palette con le anteprime e piazza i prefab in scena con un clic.
    /// </summary>
    public class PrefabPaletteWindow : EditorWindow
    {
        const float cellSize = 96f;

        List<PrefabPalette> palettes = new List<PrefabPalette>();
        int selectedPalette = 0;
        Vector2 scrollPosition;

        // Aggiunge la voce nel menu Tools.
        [MenuItem("Tools/Davide Indie Toolkit/Prefab Palette")]
        static void Open()
        {
            GetWindow<PrefabPaletteWindow>("Prefab Palette");
        }

        // Unity chiama OnEnable quando la finestra si apre.
        void OnEnable()
        {
            FindPalettes();
        }

        // Unity chiama OnProjectChange quando cambia qualcosa nel Project
        // (asset creati, cancellati, rinominati...).
        void OnProjectChange()
        {
            FindPalettes();
            Repaint();
        }

        // Cerca tutte le palette nel progetto.
        void FindPalettes()
        {
            palettes.Clear();
            string[] guids = AssetDatabase.FindAssets("t:PrefabPalette");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                PrefabPalette palette = AssetDatabase.LoadAssetAtPath<PrefabPalette>(path);
                if (palette != null)
                {
                    palettes.Add(palette);
                }
            }

            // Se la palette scelta non esiste più, torniamo alla prima.
            if (selectedPalette >= palettes.Count)
            {
                selectedPalette = 0;
            }
        }

        // Unity chiama OnGUI ogni volta che deve ridisegnare la finestra.
        void OnGUI()
        {
            if (palettes.Count == 0)
            {
                EditorGUILayout.HelpBox("Nessuna palette. Creane una: tasto destro nel Project > " +
                                        "Create > Davide Indie Toolkit > Prefab Palette.", MessageType.Info);
                return;
            }

            DrawToolbar();

            PrefabPalette palette = palettes[selectedPalette];
            if (palette.prefabs.Count == 0)
            {
                EditorGUILayout.HelpBox("Questa palette è vuota: aprila e premi \"Riempi dalla cartella\".",
                                        MessageType.Info);
                return;
            }

            DrawGrid(palette.prefabs);

            // Unity crea le anteprime un po' alla volta:
            // finché non sono tutte pronte, ridisegniamo la finestra.
            if (AssetPreview.IsLoadingAssetPreviews())
            {
                Repaint();
            }
        }

        // Riga in alto: una scheda per ogni tema e il bottone per aprire la palette.
        void DrawToolbar()
        {
            string[] names = new string[palettes.Count];
            for (int i = 0; i < palettes.Count; i++)
            {
                names[i] = palettes[i].name;
            }

            GUILayout.BeginHorizontal();
            selectedPalette = GUILayout.Toolbar(selectedPalette, names);
            if (GUILayout.Button("Apri palette", GUILayout.Width(90)))
            {
                Selection.activeObject = palettes[selectedPalette];
            }
            GUILayout.EndHorizontal();
        }

        // Griglia di anteprime, tante colonne quante ne stanno nella finestra.
        void DrawGrid(List<GameObject> prefabs)
        {
            // Due liste parallele: i prefab e quello che si vede (nome + anteprima).
            List<GameObject> validPrefabs = new List<GameObject>();
            List<GUIContent> cells = new List<GUIContent>();
            foreach (GameObject prefab in prefabs)
            {
                if (prefab == null)
                {
                    continue; // prefab cancellato dal progetto dopo aver riempito la palette
                }

                Texture preview = AssetPreview.GetAssetPreview(prefab);
                if (preview == null)
                {
                    // L'anteprima non è ancora pronta: usiamo l'iconcina piccola.
                    preview = AssetPreview.GetMiniThumbnail(prefab);
                }
                validPrefabs.Add(prefab);
                cells.Add(new GUIContent(prefab.name, preview));
            }

            int columns = (int)((position.width - 20f) / (cellSize + 4f));
            if (columns < 1)
            {
                columns = 1;
            }

            // Bottone con l'immagine sopra e il nome sotto.
            GUIStyle cellStyle = new GUIStyle(GUI.skin.button);
            cellStyle.imagePosition = ImagePosition.ImageAbove;
            cellStyle.fixedWidth = cellSize;
            cellStyle.fixedHeight = cellSize + 20f;

            scrollPosition = GUILayout.BeginScrollView(scrollPosition);
            // -1 = nessuna cella selezionata. Se clicchi, restituisce il numero della cella.
            int clicked = GUILayout.SelectionGrid(-1, cells.ToArray(), columns, cellStyle);
            GUILayout.EndScrollView();

            if (clicked >= 0)
            {
                PlaceAtOrigin(validPrefabs[clicked]);
            }
        }

        /// <summary>
        /// Crea un'istanza del prefab nella scena aperta, nel punto (0, 0, 0).
        /// L'istanza resta collegata al prefab e si toglie con Ctrl+Z.
        /// </summary>
        public static GameObject PlaceAtOrigin(GameObject prefab)
        {
            // InstantiatePrefab (e non Instantiate) tiene il collegamento al prefab:
            // se modifichi il prefab, anche l'istanza si aggiorna.
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.transform.position = Vector3.zero;

            // Registra la creazione nella cronologia di Undo (Ctrl+Z).
            Undo.RegisterCreatedObjectUndo(instance, "Piazza " + prefab.name);

            // La selezioniamo, così puoi spostarla subito.
            Selection.activeGameObject = instance;
            return instance;
        }
    }
}
