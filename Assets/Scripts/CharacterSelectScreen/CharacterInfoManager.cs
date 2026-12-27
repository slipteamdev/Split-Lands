using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.Video;

[System.Serializable]
public class CharacterDatabase
{
    public CharacterData[] characters;
}

[System.Serializable]
public class CharacterData
{
    public int id;
    public string name;
    public SkillData[] skills;
}

[System.Serializable]
public class SkillData
{
    public string name;
    public string keyboardWASD;
    public string keyboardArrows;
    public string gamepad;
    public string video;
}

public class CharacterInfoManager : MonoBehaviour
{
    public CharacterData[] characters;
    [SerializeField] private CharacterSelectionUI characterSelectionUI;

    [Header("Popup Jugador 1")]
    [SerializeField] private GameObject p1InfoPopup;
    [SerializeField] private TMP_Text p1CharacterName;
    [SerializeField] private TMP_Text p1SkillName;
    [SerializeField] private TMP_Text p1SkillCounter;
    [SerializeField] private TMP_Text p1SkillKey;

    [Header("Popup Jugador 2")]
    [SerializeField] private GameObject p2InfoPopup;
    [SerializeField] private TMP_Text p2CharacterName;
    [SerializeField] private TMP_Text p2SkillName;
    [SerializeField] private TMP_Text p2SkillCounter;
    [SerializeField] private TMP_Text p2SkillKey;

    [Header("Habilidad actual")]
    private int p1CurrentSkill = 0;
    private int p2CurrentSkill = 0;

    [Header("Videos")]
    [SerializeField] private VideoPlayer p1VideoPlayer;
    [SerializeField] private VideoPlayer p2VideoPlayer;


    private void Start()
    {
        StartCoroutine(LoadCharacterData());
    }

    private IEnumerator LoadCharacterData()
    {
        string path = Path.Combine(
            Application.dataPath,
            "Sprites",
            "StreamingAssets",
            "characters.json"
        );

        UnityWebRequest request = UnityWebRequest.Get(path);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error al cargar characters.json: " + request.error);
            yield break;
        }

        CharacterDatabase database =
            JsonUtility.FromJson<CharacterDatabase>(request.downloadHandler.text);

        if (database == null || database.characters == null)
        {
            Debug.LogError("No se han podido interpretar los datos del JSON.");
            yield break;
        }

        characters = database.characters;

        Debug.Log("Personajes cargados correctamente: " + characters.Length);
    }

    private void UpdateP1Info()
    {
        int characterIndex = characterSelectionUI.P1CurrentIndex;

        if (characters == null || characterIndex >= characters.Length)
            return;

        CharacterData character = characters[characterIndex];
        SkillData skill = character.skills[p1CurrentSkill];

        p1CharacterName.text = character.name;
        p1SkillName.text = skill.name;
        p1SkillCounter.text = (p1CurrentSkill + 1) + "/3";

        p1SkillKey.text = GetSkillKey(skill, 1);
        LoadSkillVideo(p1VideoPlayer, skill);
    }

    private void UpdateP2Info()
    {
        int characterIndex = characterSelectionUI.P2CurrentIndex;

        if (characters == null || characterIndex >= characters.Length)
            return;

        CharacterData character = characters[characterIndex];
        SkillData skill = character.skills[p2CurrentSkill];

        p2CharacterName.text = character.name;
        p2SkillName.text = skill.name;
        p2SkillCounter.text = (p2CurrentSkill + 1) + "/3";

        p2SkillKey.text = GetSkillKey(skill, 2);
        LoadSkillVideo(p2VideoPlayer, skill);
    }

    private string GetSkillKey(SkillData skill, int player)
    {
        string controlScheme = characterSelectionUI.GetControlScheme(player);

        switch (controlScheme)
        {
            case "WASD":
                return skill.keyboardWASD;

            case "Arrows":
                return skill.keyboardArrows;

            case "GamePad":
                return skill.gamepad;

            default:
                return "No disponible";
        }
    }

    // ABRIR POPUPS
    public void OpenP1Info()
    {
        p1CurrentSkill = 0;
        p1InfoPopup.SetActive(true);
        UpdateP1Info();
    }

    public void OpenP2Info()
    {
        p2CurrentSkill = 0;
        p2InfoPopup.SetActive(true);
        UpdateP2Info();
    }

    // CERRAR POPUPS
    public void CloseP1Info()
    {
        p1InfoPopup.SetActive(false);
    }

    public void CloseP2Info()
    {
        p2InfoPopup.SetActive(false);
    }

    //Navegar videos (flechas)
    // JUGADOR 1
    public void NextP1Skill()
    {
        p1CurrentSkill = (p1CurrentSkill + 1) % 3;
        UpdateP1Info();
    }

    public void PreviousP1Skill()
    {
        p1CurrentSkill = (p1CurrentSkill - 1 + 3) % 3;
        UpdateP1Info();
    }

    // JUGADOR 2
    public void NextP2Skill()
    {
        p2CurrentSkill = (p2CurrentSkill + 1) % 3;
        UpdateP2Info();
    }

    public void PreviousP2Skill()
    {
        p2CurrentSkill = (p2CurrentSkill - 1 + 3) % 3;
        UpdateP2Info();
    }

    //Videos
    private void LoadSkillVideo(VideoPlayer player, SkillData skill)
    {
        player.Stop();

        string videoPath = Path.Combine(
            Application.dataPath,
            "Sprites",
            "StreamingAssets",
            skill.video
        );

        player.source = VideoSource.Url;
        player.url = videoPath;
        player.isLooping = true;
        player.Play();
    }

}

