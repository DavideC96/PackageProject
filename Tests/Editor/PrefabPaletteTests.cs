// Test automatici: si lanciano da Window > General > Test Runner > EditMode.
// Ogni test prepara una situazione, fa un'azione e controlla il risultato con Assert.

using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Calzavaradavide83.DavideIndieToolkit.Editor.Tests
{
    public class PrefabPaletteTests
    {
        const string folderPath = "Assets/__PaletteTest";
        GameObject prefab;

        // Prima di ogni test: una cartella temporanea con un prefab dentro.
        [SetUp]
        public void SetUp()
        {
            AssetDatabase.CreateFolder("Assets", "__PaletteTest");
            GameObject temp = new GameObject("Cubo");
            prefab = PrefabUtility.SaveAsPrefabAsset(temp, folderPath + "/Cubo.prefab");
            Object.DestroyImmediate(temp);
        }

        // Dopo ogni test: cancelliamo la cartella temporanea.
        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(folderPath);
        }

        [Test]
        public void FillFromFolder_TrovaIPrefabDellaCartella()
        {
            PrefabPalette palette = ScriptableObject.CreateInstance<PrefabPalette>();
            AssetDatabase.CreateAsset(palette, folderPath + "/Palette.asset");
            palette.folder = AssetDatabase.LoadAssetAtPath<DefaultAsset>(folderPath);

            palette.FillFromFolder();

            Assert.AreEqual(1, palette.prefabs.Count);
            Assert.AreEqual(prefab, palette.prefabs[0]);
        }

        [Test]
        public void PlaceAtOrigin_CreaIstanzaCollegataEAnnullabile()
        {
            Undo.IncrementCurrentGroup();
            GameObject instance = PrefabPaletteWindow.PlaceAtOrigin(prefab);

            Assert.AreEqual(Vector3.zero, instance.transform.position);
            Assert.AreEqual(prefab, PrefabUtility.GetCorrespondingObjectFromSource(instance));

            Undo.PerformUndo();
            Assert.IsTrue(instance == null, "Ctrl+Z dovrebbe togliere l'istanza dalla scena");
        }

        // Classe finta per provare ConditionReader.
        class Bersaglio
        {
            public bool campo = true;

            bool Proprieta
            {
                get { return false; }
            }

            bool Metodo()
            {
                return true;
            }
        }

        [Test]
        public void ConditionReader_LeggeCampoProprietaEMetodo()
        {
            Bersaglio bersaglio = new Bersaglio();
            Assert.IsTrue(ConditionReader.IsTrue(bersaglio, "campo"));
            Assert.IsFalse(ConditionReader.IsTrue(bersaglio, "Proprieta"));
            Assert.IsTrue(ConditionReader.IsTrue(bersaglio, "Metodo"));
        }
    }
}
