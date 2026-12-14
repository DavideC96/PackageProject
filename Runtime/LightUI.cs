using UnityEngine;
using UnityEngine.Rendering;

public class LightUI : MonoBehaviour
{
    // Tipo di luce: 0 = Spot, 1 = Directional, 2 = Point, 3 = Area 
    public int tipo = 2;
    // Distanza massima raggiunta dalla luce (usata da Spot e Point)
    public float range = 10f;
    // Apertura del cono di luce in gradi (usata solo da Spot)
    public float spotAngle = 30f;
    // Larghezza e altezza della luce (usata solo da Area)
    public Vector2 areaSize = new Vector2(1f, 1f);
    // Colore della luce
    public Color colore = Color.white;
    // Modalità della luce: Realtime, Mixed o Baked
    public LightmapBakeType modalita = LightmapBakeType.Realtime;
    // Intensità (luminosità) della luce
    public float intensita = 1f;
    // Moltiplicatore della luce rimbalzata (illuminazione indiretta)
    public float indirectMultiplier = 1f;
    // Tipo di ombre: None, Hard o Soft
    public LightShadows tipoOmbre = LightShadows.None;
    // Quanto sono scure le ombre (da 0 a 1)
    public float forzaOmbre = 1f;
    // Risoluzione della mappa delle ombre
    public LightShadowResolution risoluzioneOmbre = LightShadowResolution.FromQualitySettings;
    // Spostamento delle ombre per evitare artefatti
    public float bias = 0.05f;
    // Spostamento delle ombre lungo la normale della superficie
    public float normalBias = 0.4f;
    // Distanza minima da cui iniziano le ombre
    public float nearPlane = 0.2f;
    // Texture che "maschera" la luce (cookie)
    public Texture cookie;
    // Dimensione del cookie (usata solo da Directional)
    public float cookieSize = 10f;
    // Se vero, disegna un alone attorno alla luce
    public bool drawHalo = false;
    // Effetto lens flare associato alla luce
    public Flare flare;
    // Priorità di rendering: Auto, ForcePixel (Important), ForceVertex (Not Important)
    public LightRenderMode renderMode = LightRenderMode.Auto;
    // Layer illuminati dalla luce (-1 = tutti)
    public int cullingMask = -1;
    // Aspetto della luce: 0 = Color, 1 = Filter and Temperature
    public int aspetto = 0;
    // Temperatura del colore in Kelvin (usata solo con Filter and Temperature)
    public float temperatura = 6570f;
}
