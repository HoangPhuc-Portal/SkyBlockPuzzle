using UnityEngine;
using UnityEngine.UI;

namespace BlockBlast.Shape
{
    /// <summary>Visual của một ô block trong UI Tray.</summary>
    public class BlockTileUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private Image image;

        public Sprite Sprite
        {
            get
            {
                return image != null ? image.sprite : null;
            }
        }

        private void Awake()
        {
            if (image == null)
            {
                image = GetComponent<Image>();
            }
        }

        public void SetSprite(Sprite sprite)
        {
            if (image == null)
            {
                image = GetComponent<Image>();
            }

            if (image == null)
            {
                Debug.LogError($"BlockTileUI trên {name} không có Image.");
                return;
            }

            image.sprite = sprite;
            // Sprite quyết định visual,
            // không tint thêm màu khác.
            image.color = Color.white;
        }

        public void Clear()
        {
            if (image == null)
            {
                return;
            }

            image.sprite = null;
        }
    }
}
