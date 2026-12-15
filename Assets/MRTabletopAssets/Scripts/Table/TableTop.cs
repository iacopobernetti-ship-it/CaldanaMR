using System;

namespace UnityEngine.XR.Templates.MRTTabletopAssets
{
    /// <summary>
    /// Piano del tavolo e posizione dei seatpost.
    ///
    /// Modificato rispetto al template: il template aveva una sola distanza dei posti dal centro
    /// (tavolo quadrato). Qui il tavolo e' rettangolare (m_TableSize) e ogni posto sta a
    /// meta' dimensione del lato che ha davanti + m_SeatMargin. Le distanze per posto servono
    /// anche a TableSeatSystem (cambio posto) e a SeatBillboard (UI e maniglie sul bordo giusto).
    /// </summary>
    public class TableTop : MonoBehaviour
    {
        public static int k_CurrentSeat = -1;

        [SerializeField]
        TableSeat[] m_Seats;
        public TableSeat[] seats => m_Seats;

        [SerializeField, Tooltip("Dimensioni del piano in metri: x = larghezza (asse X), y = profondita' (asse Z).")]
        Vector2 m_TableSize = new Vector2(0.8f, 0.8f);
        public Vector2 tableSize => m_TableSize;

        [SerializeField, Tooltip("Distanza del posto dal bordo del tavolo (il template usava 0.35).")]
        float m_SeatMargin = 0.35f;
        public float seatMargin => m_SeatMargin;

        [SerializeField, Tooltip("Piano visibile (mesh Plane di Unity, 10x10 unita'): se assegnato viene scalato su m_TableSize.")]
        Transform m_TablePlane;

        [SerializeField]
        float m_SeatOffset;
        public float seatOffset
        {
            get => m_SeatOffset;
            set => m_SeatOffset = value;
        }

        /// <summary>Distanza dal centro del posto attuale (compatibile con il template).</summary>
        public float seatDistance => GetSeatDistance(k_CurrentSeat);

        public Transform GetSeat(int seatIdx)
        {
            if (seatIdx <= -1)
                return m_Seats[0].seatTransform;

            return m_Seats[seatIdx].seatTransform;
        }

        /// <summary>True se il posto guarda lungo X (lati corti), false se lungo Z.</summary>
        bool FacesX(int seatIdx)
        {
            Vector3 f = GetSeat(seatIdx).localRotation * Vector3.forward;
            return Mathf.Abs(f.x) > Mathf.Abs(f.z);
        }

        /// <summary>Meta' del tavolo nella direzione in cui guarda il posto (dal centro al bordo del posto).</summary>
        public float GetSeatDepth(int seatIdx) => (FacesX(seatIdx) ? m_TableSize.x : m_TableSize.y) * 0.5f;

        /// <summary>Meta' del tavolo di lato rispetto al posto (dal centro allo spigolo, sinistra/destra).</summary>
        public float GetSeatHalfWidth(int seatIdx) => (FacesX(seatIdx) ? m_TableSize.y : m_TableSize.x) * 0.5f;

        /// <summary>Distanza dal centro del tavolo del posto indicato.</summary>
        public float GetSeatDistance(int seatIdx) => GetSeatDepth(seatIdx) + m_SeatMargin;

        void OnValidate()
        {
            if (m_Seats == null)
                return;

            for (int i = 0; i < m_Seats.Length; i++)
            {
                var t = m_Seats[i].seatTransform;
                if (t == null)
                    continue;
                // localRotation e non forward: il posto si calcola nello spazio del TableTop.
                t.localPosition = -(t.localRotation * Vector3.forward) * GetSeatDistance(i);
            }

            if (m_TablePlane != null)
            {
                var s = m_TablePlane.localScale;
                m_TablePlane.localScale = new Vector3(m_TableSize.x / 10f, s.y, m_TableSize.y / 10f);
            }
        }
    }

    [Serializable]
    public struct TableSeat
    {
        public Transform seatTransform;
        public int seatID;
    }
}
