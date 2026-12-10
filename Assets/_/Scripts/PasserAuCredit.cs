using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeCredit : MonoBehaviour
{
    public string Credit = "CreditScene";

    public void LancerNiveau()
    {
        SceneManager.LoadScene(Credit);
    }
}