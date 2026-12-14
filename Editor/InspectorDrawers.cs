// -----------------------------------------------------------------------------
// Qui c'è il "disegno" degli attributi di InspectorAttributes.cs.
//
// Come funziona in Unity:
// - Un PropertyDrawer dice come disegnare UN campo che ha un certo attributo.
//   Ha due metodi: GetPropertyHeight (quanto è alto) e OnGUI (cosa disegna).
// - Un DecoratorDrawer disegna qualcosa SOPRA il campo (es. un riquadro),
//   poi il campo viene disegnato normalmente.
// - Un Editor disegna l'intero Inspector di uno script: lo usiamo per
//   aggiungere i bottoni [Button] in fondo.
//
// Limite di Unity: un campo usa UN solo PropertyDrawer. Quindi [ShowIf] e
// [ReadOnly] sullo stesso campo non si sommano: vince il primo scritto.
// [InfoBox] invece si somma con tutti, perché è un decoratore.
// -----------------------------------------------------------------------------

using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Calzavaradavide83.DavideIndieToolkit.Editor
{
    /// <summary>
    /// Legge il valore di un bool dato il suo nome. Serve a [ShowIf] e [HideIf].
    /// </summary>
    public static class ConditionReader
    {
        /// <summary>
        /// Cerca nello script un campo, una proprietà o un metodo bool con questo nome
        /// e ne restituisce il valore. Se non lo trova scrive un avviso e restituisce true.
        /// </summary>
        public static bool IsTrue(object script, string name)
        {
            // "Flags" = dove cercare: pubblici, privati, normali e static.
            BindingFlags flags = BindingFlags.Instance | BindingFlags.Static |
                                 BindingFlags.Public | BindingFlags.NonPublic;

            System.Type type = script.GetType();

            // Se non lo trovo nella classe, provo nella classe "genitore", e così via.
            while (type != null)
            {
                FieldInfo field = type.GetField(name, flags);
                if (field != null && field.FieldType == typeof(bool))
                {
                    return (bool)field.GetValue(script);
                }

                PropertyInfo property = type.GetProperty(name, flags);
                if (property != null && property.PropertyType == typeof(bool))
                {
                    return (bool)property.GetValue(script);
                }

                MethodInfo method = type.GetMethod(name, flags, null, System.Type.EmptyTypes, null);
                if (method != null && method.ReturnType == typeof(bool))
                {
                    return (bool)method.Invoke(script, null);
                }

                type = type.BaseType;
            }

            Debug.LogWarning("[ShowIf/HideIf] Non trovo un bool chiamato '" + name + "' in " + script.GetType().Name);
            return true;
        }
    }

    // [ShowIf]: se la condizione è falsa il campo non si disegna e la sua altezza è zero.
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer
    {
        // shortcut: legge il bool solo dallo script principale, non da classi dentro liste o struct.
        bool IsVisible(SerializedProperty property)
        {
            ShowIfAttribute showIf = (ShowIfAttribute)attribute;
            return ConditionReader.IsTrue(property.serializedObject.targetObject, showIf.condition);
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (IsVisible(property))
            {
                return EditorGUI.GetPropertyHeight(property, label, true);
            }
            // Altezza negativa per togliere anche lo spazio tra una riga e l'altra.
            return -EditorGUIUtility.standardVerticalSpacing;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (IsVisible(property))
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }
    }

    // [HideIf]: come ShowIf ma al contrario.
    [CustomPropertyDrawer(typeof(HideIfAttribute))]
    public class HideIfDrawer : PropertyDrawer
    {
        bool IsVisible(SerializedProperty property)
        {
            HideIfAttribute hideIf = (HideIfAttribute)attribute;
            return !ConditionReader.IsTrue(property.serializedObject.targetObject, hideIf.condition);
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (IsVisible(property))
            {
                return EditorGUI.GetPropertyHeight(property, label, true);
            }
            return -EditorGUIUtility.standardVerticalSpacing;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (IsVisible(property))
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }
    }

    // [ReadOnly]: disegna il campo normale ma grigio.
    [CustomPropertyDrawer(typeof(ReadOnlyAttribute))]
    public class ReadOnlyDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            GUI.enabled = false; // da qui in poi tutto è grigio e non cliccabile
            EditorGUI.PropertyField(position, property, label, true);
            GUI.enabled = true;  // rimettiamo tutto normale
        }
    }

    // [Required]: se il riferimento è vuoto, sopra il campo compare un errore rosso.
    [CustomPropertyDrawer(typeof(RequiredAttribute))]
    public class RequiredDrawer : PropertyDrawer
    {
        const float boxHeight = 30f;

        bool IsEmpty(SerializedProperty property)
        {
            if (property.propertyType != SerializedPropertyType.ObjectReference)
            {
                return false; // [Required] ha senso solo sui riferimenti a oggetti
            }
            return property.objectReferenceValue == null;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = EditorGUI.GetPropertyHeight(property, label, true);
            if (IsEmpty(property))
            {
                height = height + boxHeight + EditorGUIUtility.standardVerticalSpacing;
            }
            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (IsEmpty(property))
            {
                Rect boxRect = new Rect(position.x, position.y, position.width, boxHeight);
                EditorGUI.HelpBox(boxRect, "'" + label.text + "' è obbligatorio.", MessageType.Error);

                // Il campo va disegnato sotto il riquadro.
                position.y = position.y + boxHeight + EditorGUIUtility.standardVerticalSpacing;
                position.height = position.height - boxHeight - EditorGUIUtility.standardVerticalSpacing;
            }
            EditorGUI.PropertyField(position, property, label, true);
        }
    }

    // [MinMaxSlider]: riga con  etichetta | numero min | barra | numero max
    [CustomPropertyDrawer(typeof(MinMaxSliderAttribute))]
    public class MinMaxSliderDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Vector2)
            {
                EditorGUI.LabelField(position, label.text, "[MinMaxSlider] va usato su un Vector2");
                return;
            }

            MinMaxSliderAttribute range = (MinMaxSliderAttribute)attribute;
            float min = property.vector2Value.x;
            float max = property.vector2Value.y;

            // Disegno l'etichetta: "position" diventa lo spazio rimasto a destra.
            position = EditorGUI.PrefixLabel(position, label);

            float numberWidth = 50f;
            float gap = 4f;
            Rect minRect = new Rect(position.x, position.y, numberWidth, position.height);
            Rect maxRect = new Rect(position.xMax - numberWidth, position.y, numberWidth, position.height);
            Rect barRect = new Rect(position.x + numberWidth + gap, position.y,
                                    position.width - 2 * (numberWidth + gap), position.height);

            min = EditorGUI.FloatField(minRect, min);
            EditorGUI.MinMaxSlider(barRect, ref min, ref max, range.min, range.max);
            max = EditorGUI.FloatField(maxRect, max);

            // Teniamo i numeri dentro i limiti, e il minimo mai più grande del massimo.
            min = Mathf.Clamp(min, range.min, range.max);
            max = Mathf.Clamp(max, min, range.max);

            property.vector2Value = new Vector2(min, max);
        }
    }

    // [InfoBox]: riquadro con un messaggio sopra il campo.
    [CustomPropertyDrawer(typeof(InfoBoxAttribute))]
    public class InfoBoxDrawer : DecoratorDrawer
    {
        public override float GetHeight()
        {
            InfoBoxAttribute infoBox = (InfoBoxAttribute)attribute;

            // L'altezza dipende da quante righe occupa il testo.
            float width = EditorGUIUtility.currentViewWidth - 60f;
            float textHeight = EditorStyles.helpBox.CalcHeight(new GUIContent(infoBox.message), width);
            if (textHeight < 38f)
            {
                textHeight = 38f; // altezza minima, per far stare l'icona
            }
            return textHeight + EditorGUIUtility.standardVerticalSpacing;
        }

        public override void OnGUI(Rect position)
        {
            InfoBoxAttribute infoBox = (InfoBoxAttribute)attribute;
            position.height = position.height - EditorGUIUtility.standardVerticalSpacing;

            MessageType type = MessageType.Info;
            if (infoBox.isWarning)
            {
                type = MessageType.Warning;
            }
            EditorGUI.HelpBox(position, infoBox.message, type);
        }
    }

    // Inspector che disegna lo script come al solito e poi un bottone per
    // ogni metodo con [Button]. "isFallback = true" vuol dire: usalo solo se
    // lo script non ha già un suo Editor.
    [CustomEditor(typeof(MonoBehaviour), true, isFallback = true)]
    [CanEditMultipleObjects]
    public class ButtonInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            BindingFlags flags = BindingFlags.Instance | BindingFlags.Static |
                                 BindingFlags.Public | BindingFlags.NonPublic;
            MethodInfo[] methods = target.GetType().GetMethods(flags);

            foreach (MethodInfo method in methods)
            {
                ButtonAttribute button = method.GetCustomAttribute<ButtonAttribute>();
                if (button == null)
                {
                    continue; // questo metodo non ha [Button]
                }
                if (method.GetParameters().Length > 0)
                {
                    continue; // un bottone non sa che parametri passare
                }

                string text = button.label;
                if (text == "")
                {
                    text = ObjectNames.NicifyVariableName(method.Name); // "fillFolder" -> "Fill Folder"
                }

                if (GUILayout.Button(text))
                {
                    // Con più oggetti selezionati, il bottone vale per tutti.
                    foreach (Object script in targets)
                    {
                        Undo.RecordObject(script, text);
                        method.Invoke(script, null);
                        EditorUtility.SetDirty(script);
                    }
                }
            }
        }
    }

    // Stesso Inspector, per gli asset (ScriptableObject) come la PrefabPalette.
    [CustomEditor(typeof(ScriptableObject), true, isFallback = true)]
    [CanEditMultipleObjects]
    public class ScriptableObjectButtonInspector : ButtonInspector
    {
    }
}
