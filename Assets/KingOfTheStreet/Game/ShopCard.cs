using System;
using System.Collections;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>A troop that the shop sells.</summary>
    public sealed class ShopCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private PressArea pressArea;
        [SerializeField] private Image background;
        [Tooltip("Behind the cat. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [Tooltip("The frame that shows while the player places this cat.")]
        [SerializeField] private GameObject selection;
        [SerializeField] private LocalizedText title;
        [SerializeField] private LocalizedText cost;
        [SerializeField] private GameObject onlyOnWater;

        [Tooltip("Holds the price, which only shows for the cats that the player has.")]
        [SerializeField] private GameObject price;

        [Header("Locked")]
        [SerializeField] private GameObject padlock;
        [Tooltip("The left one and the right one. They only show while it breaks.")]
        [SerializeField] private Image[] padlockHalves;
        [Tooltip("Seconds that it shakes before it breaks, and that its halves take to fall.")]
        [SerializeField] private float shakeTime = 0.7f;
        [SerializeField] private float breakTime = 0.6f;
        [Tooltip("How far to its side and how far down each half falls, in canvas units.")]
        [SerializeField] private Vector2 halfWay = new Vector2(34f, 46f);
        [SerializeField] private Sprite lockedPicture;
        [SerializeField] private Color lockedPortrait = Color.white;

        [Header("While it can be bought, and while it cannot")]
        [SerializeField] private Color available = Color.white;
        [SerializeField] private Color unavailable = Color.white;
        [SerializeField] private Color unavailablePortrait = Color.white;
        [SerializeField] private Color unavailablePicture = Color.white;

        private TroopData troop;
        private Sprite openPicture;
        private Color portraitColor;
        private bool isLocked;
        /// <summary>Whether the padlock has to break as soon as the player can see it.</summary>
        private bool breaks;
        private Vector2 padlockPlace;

        public TroopData Troop => troop;
        /// <summary>Whether it hides which cat it is.</summary>
        public bool IsLocked => isLocked;

        /// <summary>The pointer has come over the card of a cat that the player has, or has left it.</summary>
        public event Action<ShopCard, bool> Hovered;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!isLocked)
                Hovered?.Invoke(this, true);
        }

        public void OnPointerExit(PointerEventData eventData) => Hovered?.Invoke(this, false);

        public void Init(TroopData newTroop, Sprite sprite, Color color, Action<TroopData> pick)
        {
            troop = newTroop;
            name = troop.id;
            openPicture = sprite;
            portraitColor = color;
            cost.Set("hud.cifra", troop.cost);
            onlyOnWater.SetActive(troop.onWater);
            pressArea.Pressed += () => pick(troop);
        }

        /// <summary>A cat that the game does not have yet.</summary>
        public void InitToCome()
        {
            name = "Cat to come";
            SetLocked(true, "mejora.proximamente");
        }

        /// <summary>The cat wears something else.</summary>
        public void SetPicture(Sprite sprite)
        {
            openPicture = sprite;
            if (!isLocked)
                picture.sprite = sprite;
        }

        /// <summary>Whether it hides which cat it is. Buying it is up to the rules.</summary>
        /// <param name="isEvent">Then finding it changes nothing: the event does not give it.</param>
        public void SetLocked(bool locked, bool isEvent)
        {
            StopBreaking();
            SetLocked(locked, !locked ? troop.nameKey : isEvent ? "evento.no_disponible" : "coleccion.bloqueado");
        }

        /// <summary>The player has just found the cat. The rules already sell it, and the card shows it once the padlock has broken.</summary>
        public void BreakPadlock()
        {
            breaks = true;
            if (isActiveAndEnabled)
                StartCoroutine(Break());
        }

        private void Awake() => padlockPlace = ((RectTransform)padlock.transform).anchoredPosition;

        private void OnEnable()
        {
            if (breaks)
                StartCoroutine(Break());
        }

        // Closing the shop stops it, so it is over.
        private void OnDisable()
        {
            if (breaks && isLocked)
                SetLocked(false, false);
            else
                StopBreaking();
        }

        private void StopBreaking()
        {
            StopAllCoroutines();
            breaks = false;
            foreach (Image half in padlockHalves)
                half.gameObject.SetActive(false);
            padlock.transform.localRotation = Quaternion.identity;
            padlock.transform.localScale = Vector3.one;
            picture.transform.localScale = Vector3.one;
        }

        private IEnumerator Break()
        {
            for (float t = 0f; t < shakeTime; t += Time.unscaledDeltaTime)
            {
                // It shakes more and more.
                float force = t / shakeTime;
                padlock.transform.localRotation = Quaternion.Euler(0f, 0f, 18f * force * Mathf.Sin(t * 45f));
                padlock.transform.localScale = Vector3.one * (1f + 0.25f * force);
                yield return null;
            }

            SetLocked(false, troop.nameKey);
            float length = Mathf.Max(breakTime, Puppet.WobbleTime);
            for (float t = 0f; t < length; t += Time.unscaledDeltaTime)
            {
                float fall = Mathf.Clamp01(t / breakTime);
                for (int i = 0; i < padlockHalves.Length; i++)
                {
                    float side = i == 0 ? -1f : 1f;
                    padlockHalves[i].gameObject.SetActive(fall < 1f);
                    // First they jump a bit, and then they fall.
                    padlockHalves[i].rectTransform.anchoredPosition = padlockPlace + new Vector2(side * halfWay.x * fall, halfWay.y * fall * (1f - 2f * fall));
                    padlockHalves[i].transform.localRotation = Quaternion.Euler(0f, 0f, -side * 70f * fall);
                    padlockHalves[i].transform.localScale = Vector3.one * 1.25f;
                    padlockHalves[i].color = new Color(1f, 1f, 1f, Mathf.Clamp01(3f - 3f * fall));
                }
                float squash = Puppet.WobbleAt(t);
                picture.transform.localScale = new Vector3(1f + 0.25f * squash, 1f - 0.35f * squash, 1f);
                yield return null;
            }
            StopBreaking();
        }

        private void SetLocked(bool locked, string titleCode)
        {
            isLocked = locked;
            padlock.SetActive(locked);
            price.SetActive(!locked);
            title.Set(titleCode);
            selection.SetActive(false);
            if (!locked)
            {
                picture.sprite = openPicture;
                return;
            }
            background.color = unavailable;
            portrait.color = lockedPortrait;
            picture.sprite = lockedPicture;
            picture.color = Color.white;
        }

        /// <param name="dragged">The troop that the player is placing, or null.</param>
        /// <param name="isOffered">Whether the tutorial lets the player buy it now. Always, in the other runs.</param>
        public void Refresh(GameSession session, TroopData dragged, bool isOffered)
        {
            if (isLocked)
                return;
            bool canBuy = isOffered && session.CanBuy(troop);
            background.color = canBuy ? available : unavailable;
            portrait.color = canBuy ? portraitColor : unavailablePortrait;
            picture.color = canBuy ? Color.white : unavailablePicture;
            selection.SetActive(dragged == troop);
        }
    }
}
