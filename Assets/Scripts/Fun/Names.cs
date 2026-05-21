using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NamesData", menuName = "AlienGame/Names Data")]
public class NamesData : ScriptableObject
{
    [Header("Abouts / Backstories")]
    [TextArea(5, 10)]
    public List<string> aboutParagraphs = new List<string>
    {
        "About Paragraph"
    };

    [Header("Name Lists")]
    public List<string> firstNames = new List<string>
    {
        "Firstname"
    };

    public List<string> lastNames = new List<string>
    {
        "Lastname"
    };
}
