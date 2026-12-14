// -----------------------------------------------------------------------------
// Una "palette" è un asset (un file .asset nel progetto) con una lista di
// prefab. Ne fai una per tema: "Foresta", "Dungeon", "Città"...
//
// Si crea da: tasto destro nel Project > Create > Davide Indie Toolkit > Prefab Palette.
// Poi trascini una cartella nel campo "Folder" e premi "Riempi dalla cartella".
//
// È nella cartella Editor perché serve solo mentre costruisci i livelli,
// non nel gioco finito.
// -----------------------------------------------------------------------------

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Calzavaradavide83.DavideIndieToolkit.Editor
{
    /// <summary>
    /// Asset con la lista dei prefab di un tema, presa da una cartella del progetto.
    /// </summary>
    [CreateAssetMenu(menuName = "Davide Indie Toolkit/Prefab Palette", fileName = "NuovaPalette")]
    public class PrefabPalette : ScriptableObject
    {
        /// <summary>Cartella da cui prendere i prefab (anche nelle sottocartelle).</summary>
        [InfoBox("Una palette per tema. Trascina qui la cartella dei prefab e premi \"Riempi dalla cartella\". " +
                 "La palette appare in Tools > Davide Indie Toolkit > Prefab Palette.")]
        [Required]
        public DefaultAsset folder;

        /// <summary>I prefab trovati. Si aggiorna con il bottone, non a mano.</summary>
        [ReadOnly]
        public List<GameObject> prefabs = new List<GameObject>();

        /// <summary>
        /// Svuota la lista e la riempie con tutti i prefab della cartella e delle sottocartelle.
        /// Si può annullare con Ctrl+Z.
        /// </summary>
        [Button("Riempi dalla cartella")]
        public void FillFromFolder()
        {
            string folderPath = AssetDatabase.GetAssetPath(folder);
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                Debug.LogWarning(name + ": scegli prima una cartella nel campo 'Folder'.", this);
                return;
            }

            // Salva com'era la palette, così Ctrl+Z la riporta indietro.
            Undo.RecordObject(this, "Riempi palette");

            // FindAssets cerca tutti i prefab nella cartella. Restituisce dei GUID:
            // un GUID è il codice unico con cui Unity riconosce ogni asset.
            string[] searchFolders = new string[] { folderPath };
            string[] guids = AssetDatabase.FindAssets("t:Prefab", searchFolders);

            prefabs.Clear();
            foreach (string guid in guids)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab != null)
                {
                    prefabs.Add(prefab);
                }
            }

            // Diciamo a Unity che l'asset è cambiato e lo salviamo su disco.
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssetIfDirty(this);
        }
    }
}
