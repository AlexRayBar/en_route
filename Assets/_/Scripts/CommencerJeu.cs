using UnityEngine;
using UnityEngine.SceneManagement;

public class CommencerJeu : MonoBehaviour
{
    public string Niveau1 = "Niveau_1";

    public void LancerNiveau()
    {
        SceneManager.LoadScene(Niveau1);
    }
}