using UnityEngine;

namespace Cainos.PixelArtTopDown_Basic
{
    // Script gắn ở cầu thang trong map: khi nhân vật/quái đi qua thì đổi Layer và Sorting Layer để lên/xuống tầng đúng thứ tự hiển thị
    public class LayerTrigger : MonoBehaviour
    {
        public string layer;        // Tên Physics Layer muốn chuyển sang (vd: Layer 1, Layer 2)
        public string sortingLayer; // Tên Sorting Layer hiển thị hình ảnh

        private void OnTriggerExit2D(Collider2D other)
        {
            int targetLayer = LayerMask.NameToLayer(layer);
            if (targetLayer != -1)
            {
                other.gameObject.layer = targetLayer;
            }

            // Kiểm tra null vì một số collider con (như hitbox vũ khí) không có SpriteRenderer
            SpriteRenderer rootSr = other.gameObject.GetComponent<SpriteRenderer>();
            if (rootSr != null)
            {
                rootSr.sortingLayerName = sortingLayer;
            }

            // Đổi luôn Sorting Layer cho tất cả SpriteRenderer con bên trong
            SpriteRenderer[] srs = other.gameObject.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer sr in srs)
            {
                sr.sortingLayerName = sortingLayer;
            }
        }
    }
}
