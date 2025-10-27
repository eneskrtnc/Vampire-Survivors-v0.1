using UnityEngine;

public class Health : MonoBehaviour
{
    [field: SerializeField] public int BaseMaxHp { get; private set; }
    public int BonusMaxHp { get; private set; }
    public int TempMaxHpDelta { get; private set; }
    public int MaxHp => BaseMaxHp + BonusMaxHp + TempMaxHpDelta;
    public int CurrentHp { get; private set; }
    public bool IsAlive { get; private set; }
    public float Fill01 => MaxHp == 0 ? 0f : (float)CurrentHp / MaxHp;
    public enum MaxHpSource { Permanent, Temporary }
    [SerializeField] private PooledObject pooledObject;
    void Awake()
    {
        pooledObject = GetComponent<PooledObject>();
        BonusMaxHp = 0;
    }
    void OnEnable()
    {
        TempMaxHpDelta = 0;
        CurrentHp = MaxHp;
        IsAlive = true;
    }

    public void ApplyMaxHpDelta(int amount, MaxHpSource source)
    {
        if (!IsAlive) return;
        int oldMax = MaxHp;

        if (source == MaxHpSource.Permanent)
        {
            BonusMaxHp = Mathf.Max(0, BonusMaxHp + amount);
        }
        else
        {
            TempMaxHpDelta = Mathf.Max(0, TempMaxHpDelta + amount);
        }


        if (MaxHp < 1)
        {
            int need = 1 - MaxHp; // pozitif
            if (source == MaxHpSource.Permanent)
                BonusMaxHp += need;
            else
                TempMaxHpDelta += need;
        }

        if (CurrentHp > MaxHp)
            CurrentHp = MaxHp;
    }

    public void Heal(int healedHp)
    {
        if (!IsAlive) return;
        if (healedHp < 0)
        {
            Debug.LogWarning("Canına negatif sayı ekleyemezsin DecreaseHp methodunu kullan.");
            return;
        }

        if (CurrentHp + healedHp > MaxHp)
            CurrentHp = MaxHp;
        else
            CurrentHp += healedHp;
    }
    public void TakeDamage(int damage)
    {
        if (!IsAlive) return;
        if (damage < 0)
        {
            Debug.LogWarning("Canından negatif sayı çıkaranazsın pozitif sayı kullan.");
            return;
        }
        CurrentHp -= damage;
        if (CurrentHp < 0)
            CurrentHp = 0;

        if (CurrentHp <= 0 && IsAlive)
        {
            OnDeath();
        }
    }
    void OnDeath()
    {

        if (CurrentHp > 0)
        {
            Debug.LogWarning("Boşuna OnDeath metodu çağırılıyor");
            return;
        }
        IsAlive = false;
        pooledObject.ReturnToPool();
    }
}
