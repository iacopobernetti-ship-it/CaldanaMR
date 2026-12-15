using System;

namespace UnityEngine.XR.Templates.MRTTabletopAssets
{
    /// <summary>
    /// Ruota UI e maniglie verso il posto attuale.
    ///
    /// Modificato rispetto al template: con un tavolo rettangolare ruotare non basta, perche' il
    /// bordo davanti a un posto sui lati corti e' piu' lontano dal centro di quello sui lati lunghi.
    /// Gli elementi qui sotto sono posizionati in scena per il posto 0 (lato lungo, -Z) e
    /// vengono spostati della differenza tra il posto attuale e il posto 0:
    /// - m_ShiftSelfWithSeat: sposta l'intero oggetto verso l'esterno (Table UI).
    /// - m_SeatAnchored: figli spostati in profondita' (bordo davanti) e/o di lato (spigoli).
    /// - m_KeepTableAligned: figli che rappresentano il tavolo stesso (volumi, sagome) e
    ///   che quindi non devono ruotare con il posto.
    /// Senza TableTop assegnato si comporta come l'originale: solo rotazione.
    /// </summary>
    public class SeatBillboard : MonoBehaviour
    {
        [Serializable]
        public struct SeatAnchoredElement
        {
            public Transform target;
            [Tooltip("Sposta verso l'esterno della differenza di profondita' del bordo.")]
            public bool followDepth;
            [Tooltip("Sposta lateralmente (x locale) della differenza di meta' larghezza: per elementi sugli spigoli.")]
            public bool followHalfWidth;
        }

        [SerializeField]
        TableTop m_TableTop;

        [SerializeField]
        bool m_ShiftSelfWithSeat;

        [SerializeField]
        SeatAnchoredElement[] m_SeatAnchored = Array.Empty<SeatAnchoredElement>();

        [SerializeField]
        Transform[] m_KeepTableAligned = Array.Empty<Transform>();

        Vector3 m_BaseLocalPosition;
        Vector3[] m_BaseAnchoredPositions;
        bool m_Initialized;

        void Awake()
        {
            Initialize();
        }

        void Initialize()
        {
            if (m_Initialized)
                return;
            m_Initialized = true;

            m_BaseLocalPosition = transform.localPosition;
            m_BaseAnchoredPositions = new Vector3[m_SeatAnchored.Length];
            for (int i = 0; i < m_SeatAnchored.Length; i++)
            {
                if (m_SeatAnchored[i].target != null)
                    m_BaseAnchoredPositions[i] = m_SeatAnchored[i].target.localPosition;
            }
        }

        public void RotateBillboard(int seatID)
        {
            Initialize();

            Quaternion rotation = Quaternion.Euler(0, SeatIDToAngle(seatID), 0);
            transform.localRotation = rotation;

            if (m_TableTop == null)
                return;

            int seat = seatID < 0 ? 0 : seatID;
            float depthDelta = m_TableTop.GetSeatDepth(seat) - m_TableTop.GetSeatDepth(0);
            float widthDelta = m_TableTop.GetSeatHalfWidth(seat) - m_TableTop.GetSeatHalfWidth(0);

            if (m_ShiftSelfWithSeat)
                transform.localPosition = m_BaseLocalPosition + rotation * new Vector3(0, 0, -depthDelta);

            for (int i = 0; i < m_SeatAnchored.Length; i++)
            {
                var e = m_SeatAnchored[i];
                if (e.target == null)
                    continue;

                // Gli spostamenti sono nello spazio locale del billboard (gia' ruotato), dove il
                // posto sta sempre verso -Z: lo si converte nello spazio del genitore del target.
                Vector3 baseLocal = m_BaseAnchoredPositions[i];
                Vector3 basePos = transform.InverseTransformPoint(e.target.parent.TransformPoint(baseLocal));
                Vector3 pos = basePos;
                if (e.followDepth)
                    pos.z -= depthDelta;
                if (e.followHalfWidth)
                    pos.x += Mathf.Sign(basePos.x) * widthDelta;
                e.target.localPosition = baseLocal + e.target.parent.InverseTransformVector(transform.TransformVector(pos - basePos));
            }

            foreach (var t in m_KeepTableAligned)
            {
                if (t != null)
                    t.rotation = transform.parent != null ? transform.parent.rotation : Quaternion.identity;
            }
        }

        float SeatIDToAngle(int seatID)
        {
            switch (seatID)
            {
                case 0:
                    return 0;
                case 1:
                    return 180;
                case 2:
                    return 270;
                case 3:
                    return 90;
                default:
                    return 0;
            }
        }
    }
}
