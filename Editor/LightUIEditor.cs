using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

//Un object con LightUI come script aggiunto eredita quello che c'è scritto in questo script
[CustomEditor(typeof(LightUI))]
public class LightUIEditor : Editor
{
    // Nomi mostrati nel menu "Type" del light component standard di unity
    string[] nomiTipo = new string[] { "Spot", "Directional", "Point", "Area" };
    string[] nomiAspetto = new string[] { "Color", "Filter and Temperature" };

    // Metodo chiamato per ridisegnare la UI
    public override void OnInspectorGUI()
    {
        // Prende lo SCRIPT A attaccato al GameObject selezionato
        LightUI luce = (LightUI)target;

        luce.tipo = EditorGUILayout.Popup("Type", luce.tipo, nomiTipo);

        if (luce.tipo == 0 || luce.tipo == 2)
        {
            luce.range = Mathf.Max(0f, EditorGUILayout.FloatField("Range", luce.range));
        }


        if (luce.tipo == 0)
        {

            luce.spotAngle = EditorGUILayout.Slider("Spot Angle", luce.spotAngle, 1f, 179f);
        }


        if (luce.tipo == 3)
        {

            luce.areaSize = EditorGUILayout.Vector2Field("Width / Height", luce.areaSize);

        }


        luce.aspetto = EditorGUILayout.Popup("Light Appearance", luce.aspetto, nomiAspetto);


        if (luce.aspetto == 0)
        {
            luce.colore = EditorGUILayout.ColorField("Color", luce.colore);
        }

        else
        {

            luce.colore = EditorGUILayout.ColorField("Filter", luce.colore);

            luce.temperatura = EditorGUILayout.Slider("Temperature", luce.temperatura, 1500f, 20000f);
        }
        luce.modalita = (LightmapBakeType)EditorGUILayout.EnumPopup("Mode", luce.modalita);
        luce.intensita = Mathf.Max(0f, EditorGUILayout.FloatField("Intensity", luce.intensita));
        luce.indirectMultiplier = Mathf.Max(0f, EditorGUILayout.FloatField("Indirect Multiplier", luce.indirectMultiplier));
        luce.tipoOmbre = (LightShadows)EditorGUILayout.EnumPopup("Shadow Type", luce.tipoOmbre);

        if (luce.tipoOmbre != LightShadows.None)
        {
            // Apre un riquadro grigio che raggruppa le opzioni delle ombre
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            luce.forzaOmbre = EditorGUILayout.Slider("Strength", luce.forzaOmbre, 0f, 1f);
            luce.risoluzioneOmbre = (LightShadowResolution)EditorGUILayout.EnumPopup("Resolution", luce.risoluzioneOmbre);
            luce.bias = EditorGUILayout.Slider("Bias", luce.bias, 0f, 2f);
            luce.normalBias = EditorGUILayout.Slider("Normal Bias", luce.normalBias, 0f, 3f);
            luce.nearPlane = EditorGUILayout.Slider("Near Plane", luce.nearPlane, 0.1f, 10f);
            // Chiude il riquadro delle ombre
            EditorGUILayout.EndVertical();
        }

        // Spazio per separare le sezioni
        EditorGUILayout.Space();
        // Casella per trascinare una texture come cookie (false = niente oggetti della scena)
        luce.cookie = (Texture)EditorGUILayout.ObjectField("Cookie", luce.cookie, typeof(Texture), false);


        if (luce.tipo == 1)
        {
            // Campo numerico per la dimensione del cookie
            luce.cookieSize = EditorGUILayout.FloatField("Cookie Size", luce.cookieSize);
        }

        // Spunta per attivare l'alone
        luce.drawHalo = EditorGUILayout.Toggle("Draw Halo", luce.drawHalo);
        // Casella per trascinare un asset Flare
        luce.flare = (Flare)EditorGUILayout.ObjectField("Flare", luce.flare, typeof(Flare), false);
        // Menu a tendina per la priorità di rendering
        luce.renderMode = (LightRenderMode)EditorGUILayout.EnumPopup("Render Mode", luce.renderMode);

        // Prepara un elenco di 32 nomi, uno per ogni layer di Unity
        string[] nomiLayer = new string[32];
        // Ripete per ognuno dei 32 layer
        for (int i = 0; i < 32; i++)
        {
            // Legge il nome del layer dalle impostazioni del progetto
            nomiLayer[i] = LayerMask.LayerToName(i);
            // Se il layer non ha nome
            if (nomiLayer[i] == "")
            {
                // Gli dà un nome generico così la voce non resta vuota
                nomiLayer[i] = "Layer " + i;
            }
        }
        // Menu a scelta multipla per i layer illuminati
        luce.cullingMask = EditorGUILayout.MaskField("Culling Mask", luce.cullingMask, nomiLayer);

        // Se l'utente ha cambiato qualcosa in questo disegno
        if (GUI.changed)
        {
            // Segna l'oggetto come modificato così Unity salva i nuovi valori
            EditorUtility.SetDirty(luce);
        }
    }
}
