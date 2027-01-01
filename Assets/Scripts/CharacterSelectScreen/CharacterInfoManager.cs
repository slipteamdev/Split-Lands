using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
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

[System.Serializable]
public class ControlIconData
{
    public string controlScheme;
    public string key;
    public Sprite icon;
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
    //[SerializeField] private TMP_Text p1SkillKey;
    [SerializeField] private Image p1SkillKeyIcon;

    [Header("Popup Jugador 2")]
    [SerializeField] private GameObject p2InfoPopup;
    [SerializeField] private TMP_Text p2CharacterName;
    [SerializeField] private TMP_Text p2SkillName;
    [SerializeField] private TMP_Text p2SkillCounter;
    //[SerializeField] private TMP_Text p2SkillKey;
    [SerializeField] private Image p2SkillKeyIcon;

    [Header("Habilidad actual")]
    private int p1CurrentSkill = 0;
    private int p2CurrentSkill = 0;
    public bool P1PopupOpen { get; private set; } = false;
    public bool P2PopupOpen { get; private set; } = false;

    [Header("Videos")]
    [SerializeField] private VideoPlayer p1VideoPlayer;
    [SerializeField] private VideoPlayer p2VideoPlayer;

    [Header("Iconos de controles")]
    [SerializeField] private ControlIconData[] controlIcons;

    [Header("Iconos de habilidades")]
    [SerializeField] private Image[] p1SkillIcons;
    [SerializeField] private Image[] p2SkillIcons;

    [SerializeField] private Sprite[] characterSkillIcons;

    [Header("Pausa entre cambios de habilidad")]
    [SerializeField] private float gamepadNavigationDelay = 0.3f;
    private float p1NextNavigationTime = 0f;
    private float p2NextNavigationTime = 0f;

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

    //Teclas
    private Sprite GetSkillIcon(SkillData skill, int player)
    {
        string controlScheme = characterSelectionUI.GetControlScheme(player);
        string key = GetSkillKey(skill, player);

        foreach (ControlIconData controlIcon in controlIcons)
        {
            if (controlIcon.controlScheme == controlScheme &&
                controlIcon.key == key)
            {
                return controlIcon.icon;
            }
        }

        return null;
    }

    //Iconos habilidades
    private void UpdateSkillIcons(Image[] icons, int characterIndex, int currentSkill)
    {
        for (int i = 0; i < 3; i++)
        {
            icons[i].sprite = characterSkillIcons[characterIndex * 3 + i];

            if (i == currentSkill)
            {
                icons[i].color = Color.white;
            }
            else
            {
                icons[i].color = new Color(0.4f, 0.4f, 0.4f, 0.5f);
            }

            icons[i].preserveAspect = true;
        }
    }

    private void UpdateP1Info()
    {
        int characterIndex = characterSelectionUI.P1CurrentIndex;

        if (characters == null || characterIndex >= characters.Length)
            return;

        CharacterData character = characters[characterIndex];
        SkillData skill = character.skills[p1CurrentSkill];
        UpdateSkillIcons(p1SkillIcons, characterIndex, p1CurrentSkill);

        p1CharacterName.text = character.name;
        p1SkillName.text = skill.name;
        //p1SkillCounter.text = (p1CurrentSkill + 1) + "/3";

        p1SkillKeyIcon.sprite = GetSkillIcon(skill, 1);
        p1SkillKeyIcon.preserveAspect = true;

        LoadSkillVideo(p1VideoPlayer, skill);
    }

    private void UpdateP2Info()
    {
        int characterIndex = characterSelectionUI.P2CurrentIndex;

        if (characters == null || characterIndex >= characters.Length)
            return;

        CharacterData character = characters[characterIndex];
        SkillData skill = character.skills[p2CurrentSkill];
        UpdateSkillIcons(p2SkillIcons, characterIndex, p2CurrentSkill);

        p2CharacterName.text = character.name;
        p2SkillName.text = skill.name;
        //p2SkillCounter.text = (p2CurrentSkill + 1) + "/3";


        p2SkillKeyIcon.sprite = GetSkillIcon(skill, 2);
        p2SkillKeyIcon.preserveAspect = true;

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
        P1PopupOpen = true;
        p1CurrentSkill = 0;
        p1InfoPopup.SetActive(true);
        UpdateP1Info();
    }

    public void OpenP2Info()
    {
        P2PopupOpen = true;
        p2CurrentSkill = 0;
        p2InfoPopup.SetActive(true);
        UpdateP2Info();
    }

    // CERRAR POPUPS
    public void CloseP1Info()
    {
        P1PopupOpen = false;
        p1InfoPopup.SetActive(false);
    }

    public void CloseP2Info()
    {
        P2PopupOpen = false;
        p2InfoPopup.SetActive(false);
    }

    public void ToggleP1Popup()
    {
        if (P1PopupOpen)
        {
            CloseP1Info();
        }
        else
        {
            OpenP1Info();
        }
    }

    public void ToggleP2Popup()
    {
        if (P2PopupOpen)
        {
            CloseP2Info();
        }
        else
        {
            OpenP2Info();
        }
    }

    //Navegar videos (flechas)
    // JUGADOR 1
    public void NextP1Skill()
    {
        if (characterSelectionUI.GetControlScheme(1) == "GamePad")
        {
            if (Time.time < p1NextNavigationTime) return;

            p1NextNavigationTime = Time.time + gamepadNavigationDelay;
        }
        p1CurrentSkill = (p1CurrentSkill + 1) % 3;
        UpdateP1Info();
    }

    public void PreviousP1Skill()
    {
        if (characterSelectionUI.GetControlScheme(1) == "GamePad")
        {
            if (Time.time < p1NextNavigationTime) return;

            p1NextNavigationTime = Time.time + gamepadNavigationDelay;
        }
        p1CurrentSkill = (p1CurrentSkill - 1 + 3) % 3;
        UpdateP1Info();
    }

    // JUGADOR 2
    public void NextP2Skill()
    {
        if (characterSelectionUI.GetControlScheme(2) == "GamePad")
        {
            if (Time.time < p2NextNavigationTime) return;

            p2NextNavigationTime = Time.time + gamepadNavigationDelay;
        }

        p2CurrentSkill = (p2CurrentSkill + 1) % 3;
        UpdateP2Info();
    }

    public void PreviousP2Skill()
    {
        if (characterSelectionUI.GetControlScheme(2) == "GamePad")
        {
            if (Time.time < p2NextNavigationTime) return;

            p2NextNavigationTime = Time.time + gamepadNavigationDelay;
        }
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

