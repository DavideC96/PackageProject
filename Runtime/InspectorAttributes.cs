// -----------------------------------------------------------------------------
// Attributi per l'Inspector.
//
// Un attributo è un'"etichetta" che metti sopra un campo o un metodo, tra
// parentesi quadre: [ReadOnly], [Button] ecc. Da solo non fa nulla: dice solo
// all'editor di Unity "disegna questo campo in modo speciale".
// Il disegno vero sta nella cartella Editor (InspectorDrawers.cs).
//
// Stanno qui in Runtime (e non in Editor) perché li usi anche sui tuoi script
// di gioco, che finiscono nella build.
// -----------------------------------------------------------------------------

using System;
using UnityEngine;

namespace Calzavaradavide83.DavideIndieToolkit
{
    /// <summary>
    /// Mette un bottone nell'Inspector che chiama il metodo (il metodo non deve avere parametri).
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ButtonAttribute : Attribute
    {
        /// <summary>Testo del bottone. Se è vuoto si usa il nome del metodo.</summary>
        public string label;

        /// <summary>Bottone con il nome del metodo.</summary>
        public ButtonAttribute()
        {
            label = "";
        }

        /// <summary>Bottone con un testo scelto da te.</summary>
        public ButtonAttribute(string label)
        {
            this.label = label;
        }
    }

    /// <summary>
    /// Mostra il campo solo se un bool dello script è vero.
    /// Esempio: [ShowIf("usaTimer")] public float durata;
    /// </summary>
    public class ShowIfAttribute : PropertyAttribute
    {
        /// <summary>Nome del bool da controllare (campo, proprietà o metodo).</summary>
        public string condition;

        /// <summary>Crea l'attributo con il nome del bool da controllare.</summary>
        public ShowIfAttribute(string condition)
        {
            this.condition = condition;
        }
    }

    /// <summary>
    /// Nasconde il campo se un bool dello script è vero (il contrario di ShowIf).
    /// </summary>
    public class HideIfAttribute : PropertyAttribute
    {
        /// <summary>Nome del bool da controllare (campo, proprietà o metodo).</summary>
        public string condition;

        /// <summary>Crea l'attributo con il nome del bool da controllare.</summary>
        public HideIfAttribute(string condition)
        {
            this.condition = condition;
        }
    }

    /// <summary>
    /// Per i riferimenti (oggetti, asset): se il campo è vuoto mostra un errore rosso.
    /// </summary>
    public class RequiredAttribute : PropertyAttribute
    {
    }

    /// <summary>
    /// Per un Vector2: x è il minimo, y è il massimo.
    /// Li scegli con una barra a due maniglie.
    /// </summary>
    public class MinMaxSliderAttribute : PropertyAttribute
    {
        /// <summary>Valore più basso della barra.</summary>
        public float min;

        /// <summary>Valore più alto della barra.</summary>
        public float max;

        /// <summary>Crea la barra da min a max.</summary>
        public MinMaxSliderAttribute(float min, float max)
        {
            this.min = min;
            this.max = max;
        }
    }

    /// <summary>
    /// Il campo si vede ma è grigio: non si può modificare dall'Inspector.
    /// </summary>
    public class ReadOnlyAttribute : PropertyAttribute
    {
    }

    /// <summary>
    /// Mostra un riquadro con un messaggio sopra il campo.
    /// </summary>
    public class InfoBoxAttribute : PropertyAttribute
    {
        /// <summary>Testo del riquadro.</summary>
        public string message;

        /// <summary>Se true il riquadro è giallo (avviso), se false è azzurro (informazione).</summary>
        public bool isWarning;

        /// <summary>Riquadro informativo.</summary>
        public InfoBoxAttribute(string message)
        {
            this.message = message;
            isWarning = false;
        }

        /// <summary>Riquadro informativo o di avviso.</summary>
        public InfoBoxAttribute(string message, bool isWarning)
        {
            this.message = message;
            this.isWarning = isWarning;
        }
    }
}
