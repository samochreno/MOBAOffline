using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Abilities : MonoBehaviour
{
    [System.Serializable]
    private class AbilityUI
    {
        public Image imageLight;
        public Image imageDark;
        [HideInInspector] public bool isCooldown;
        public KeyCode keyCode;
        public TextMeshProUGUI countdown;
        [HideInInspector] public float countdownCount;
        public TextMeshProUGUI bindText;
        [HideInInspector] public Ability ability;
        [HideInInspector] public int ID;
    }

    private Color32 lightColor = new Color32(255, 255, 255, 255);
    private Color32 darkColor = new Color32(129, 129, 129, 255);
    [SerializeField] private AbilityUI[] abilities;


    private Vector3 position;
    [SerializeField] private Canvas skillshotCanvas;
    [SerializeField] private Image skillshotArrow;
    
    [SerializeField] private Image targetCircle;
    [SerializeField] private Canvas targetCanvas;
    [SerializeField] private Image rangeCircle;
    [SerializeField] private Canvas rangeCanvas;
    private Vector3 posUp;
    [SerializeField] private float maxAbility2Distance;
    private int selectedAbility;
    private bool castingAbility;
    private bool castingUIAbility;

    private void Start()
    {
        foreach(AbilityUI thisAbility in abilities)
        {
            thisAbility.imageDark.fillAmount = 0;
            thisAbility.imageLight.color = lightColor;
            thisAbility.isCooldown = false;
            thisAbility.countdown.SetText(string.Empty);
        }

        for(int i = 0; i < abilities.Length; i += 1)
        {
            abilities[i].ID = i;
        }

        abilities[0].ability = Global.playerController.champion.ability1;
        abilities[1].ability = Global.playerController.champion.ability2;
        abilities[2].ability = Global.playerController.champion.ability3;
        abilities[3].ability = Global.playerController.champion.ability4;

        RefreshBindText();

        skillshotArrow.enabled = false;
        targetCircle.enabled = false;
        rangeCircle.enabled = false;
    }

    private void Update()
    {
        if(castingAbility == true)
        {
            if(Input.GetMouseButtonDown(0))
            {
                UseAbility();
            }

            if(Input.GetMouseButtonDown(1))
            {
                SetRangeImage(false, selectedAbility, true);
            }
        }

        foreach(AbilityUI thisAbility in abilities)
        {
            if(Input.GetKey(thisAbility.keyCode) && thisAbility.isCooldown == false)
            {
                if(Input.GetKeyDown(thisAbility.keyCode))
                {
                    selectedAbility = thisAbility.ID;
                    
                    SetRangeImage(true, thisAbility.ID, true);

                    if(thisAbility.ability.type == AbilityType.InstantCast) UseAbility();
                }
            }

            if(Input.GetKeyUp(thisAbility.keyCode))
            {
                SetRangeImage(false, thisAbility.ID, false);
            }

            if(thisAbility.isCooldown == true)
            {
                thisAbility.imageDark.fillAmount -= 1 / thisAbility.ability.cooldown * Time.deltaTime;

                thisAbility.countdownCount -= Time.deltaTime;

                if(thisAbility.countdownCount >= 1)
                {
                    thisAbility.countdown.SetText(((int)thisAbility.countdownCount).ToString());
                }
                else if(thisAbility.countdownCount < 1)
                {
                    thisAbility.countdown.SetText(thisAbility.countdownCount.ToString("f1"));
                }

                if(thisAbility.imageDark.fillAmount <= 0)
                {
                    thisAbility.imageDark.fillAmount = 0;
                    thisAbility.imageLight.color = lightColor;
                    thisAbility.isCooldown = false;
                    thisAbility.countdownCount = 0;
                    thisAbility.countdown.SetText(string.Empty);
                }

                SetRangeImage(false, thisAbility.ID, false);
            }
        }

        RaycastHit hit;
        Ray ray = Global.mainCamera.ScreenPointToRay(Input.mousePosition);

        if(Physics.Raycast(ray, out hit, Mathf.Infinity, Global.groundLayer))
        {
            position = new Vector3(hit.point.x, hit.point.y, hit.point.z);

            var playerPos = PlayerController.Instance.transform.position;
            Quaternion transRot = Quaternion.LookRotation(position - PlayerController.Instance.transform.position);
            transRot.eulerAngles = new Vector3(0, transRot.eulerAngles.y,transRot.eulerAngles.z);
        
            skillshotCanvas.transform.rotation = Quaternion.Lerp(transRot, skillshotCanvas.transform.rotation, 0f);
            skillshotCanvas.transform.position = new Vector3(playerPos.x, Global.groundHeight, playerPos.z);

            if(hit.transform.gameObject != this.gameObject)
            {
                posUp = new Vector3(hit.point.x, 10f, hit.point.z);
                position = hit.point;
            }

            rangeCanvas.transform.position = new Vector3(playerPos.x, Global.groundHeight, playerPos.z);

            var center = new Vector2(rangeCanvas.transform.position.x, rangeCanvas.transform.position.z);
            var targetPos = new Vector2(hit.point.x, hit.point.z);
            var radius = maxAbility2Distance;
            var distance = Vector2.Distance(center, targetPos);

            if(distance <= radius)
            {
                targetCanvas.transform.position = new Vector3(targetPos.x, Global.groundHeight, targetPos.y);
            }
            else if(distance > radius)
            {
                var u = targetPos - center;
                var udlhe = u / distance;
                var newPos = udlhe * radius;
                newPos += center;

                targetCanvas.transform.position = new Vector3(newPos.x, Global.groundHeight, newPos.y);
            }
        }
    }

    private void SetRangeImage(bool input, int inputID, bool turnOffUICasting)
    {
        if(inputID != selectedAbility) return;

        if(castingUIAbility == true)
        {
            if(turnOffUICasting == false) return;
            else if(turnOffUICasting == true) castingUIAbility = input;
        }

        castingAbility = input;

        skillshotArrow.enabled = false;
        rangeCircle.enabled = false;
        targetCircle.enabled = false;

        switch(abilities[selectedAbility].ability.type)
        {
            case AbilityType.Skillshot:
                skillshotArrow.enabled = input;
                break;
            case AbilityType.Ground:
                rangeCircle.enabled = input;
                targetCircle.enabled = input;
                break;
        }
    }

    public void UseAbility()
    {
        var thisAbility = abilities[selectedAbility];

        if(thisAbility.isCooldown == true) return;

        thisAbility.ability.Use(gameObject);
        thisAbility.isCooldown = true;
        thisAbility.imageDark.fillAmount = 1;
        thisAbility.imageLight.color = darkColor;
        thisAbility.countdownCount = thisAbility.ability.cooldown;
        thisAbility.countdown.SetText(thisAbility.ability.cooldown.ToString());
        SetRangeImage(false, selectedAbility, true);
        print("Used ability " + selectedAbility + ".");
    }

    public void UIUseAbility(int inputAbility)
    {
        var thisAbility = abilities[inputAbility];

        if(thisAbility.isCooldown == true) return;

        castingUIAbility = true;
        selectedAbility = inputAbility;
        SetRangeImage(true, selectedAbility, true);

        if(thisAbility.ability.type == AbilityType.InstantCast) UseAbility();
    }

    private void RefreshBindText()
    {
        foreach(AbilityUI thisAbility in abilities)
        {
            thisAbility.bindText.SetText(thisAbility.keyCode.ToString());
        }
    }
}
