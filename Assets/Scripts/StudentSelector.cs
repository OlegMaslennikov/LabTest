using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StudentSelector : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    public Text displayText;

    void Start()
    {
        dropdown.ClearOptions();
        dropdown.AddOptions(new System.Collections.Generic.List<string>(StudentList.Names));
    }

    public void OnStudentSelected(int index)
    {
        displayText.text = StudentList.Names[index];
    }
}