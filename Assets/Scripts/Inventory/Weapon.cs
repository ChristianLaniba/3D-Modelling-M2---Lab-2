using UnityEngine;
using System.Collections;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Data")]
    public Weapon_Data data;
    
    [Header("Transforms")]
    public Transform fire_Point;
    public Transform attack_Point;
    public Transform spawn_Point;
    
    private float last_Attack_Time;
    private float last_Special_Time;
    private AudioSource audio_Source;
    private Player_Mana player_Mana;
    private Player_Health player_Health;
    private int current_Enhanced_Ammo = 0;
    
    void Start()
    {
        audio_Source = GetComponent<AudioSource>();
        if (audio_Source == null)
            audio_Source = gameObject.AddComponent<AudioSource>();
        
        player_Mana = GetComponentInParent<Player_Mana>();
        player_Health = GetComponentInParent<Player_Health>();
        
        if (data != null && data.weapon_Class == Weapon_Data.Weapon_Class.Ranger)
        {
            current_Enhanced_Ammo = data.max_Enhanced_Ammo;
        }
    }
    
    void Update()
    {
        if (data == null) return;
        
        if (Input_Manager.Instance != null && Input_Manager.Instance.GetMouseButtonDown(0))
        {
            Attack();
        }
        
        if (Input_Manager.Instance != null && Input_Manager.Instance.GetMouseButtonDown(1))
        {
            Special_Ability();
        }
    }
    
    public bool Can_Attack()
    {
        return Time.time >= last_Attack_Time + data.attack_Speed;
    }
    
    void Attack()
    {
        if (!Can_Attack()) return;
        if (data == null) return;
        
        switch (data.weapon_Class)
        {
            case Weapon_Data.Weapon_Class.Warrior:
                Warrior_Attack();
                break;
            case Weapon_Data.Weapon_Class.Ranger:
                Ranger_Attack();
                break;
            case Weapon_Data.Weapon_Class.Mage:
                Mage_Attack(false);
                break;
            case Weapon_Data.Weapon_Class.Summoner:
                Summoner_Attack();
                break;
            case Weapon_Data.Weapon_Class.Leech:
                Leech_Attack();
                break;
        }
        
        last_Attack_Time = Time.time;
    }
    
    void Special_Ability()
    {
        if (data == null) return;
        
        switch (data.weapon_Class)
        {
            case Weapon_Data.Weapon_Class.Mage:
                Mage_Attack(true);
                break;
            case Weapon_Data.Weapon_Class.Summoner:
                Debug.Log("Summoner retreat - to be implemented");
                break;
            case Weapon_Data.Weapon_Class.Ranger:
                StartCoroutine(Rapid_Fire());
                break;
            case Weapon_Data.Weapon_Class.Warrior:
                Warrior_Special();
                break;
            case Weapon_Data.Weapon_Class.Leech:
                StartCoroutine(Blood_Rage());
                break;
        }
        
        last_Special_Time = Time.time;
    }
    
    void Warrior_Attack()
    {
        Play_Sound(data.attack_Sound);
        float final_Damage = data.Get_Randomized_Base_Damage();
        
        if (attack_Point != null)
        {
            Collider[] hit_Enemies = Physics.OverlapBox(attack_Point.position, 
                new Vector3(data.attack_Width, data.attack_Height, data.attack_Range), 
                attack_Point.rotation, LayerMask.GetMask("Enemy"));
            
            foreach (Collider enemy in hit_Enemies)
            {
                Titanhorn_AI titanhorn = enemy.GetComponent<Titanhorn_AI>();
                if (titanhorn != null)
                {
                    titanhorn.TakeDamage((int)final_Damage);
                    Play_Sound(data.hit_Sound, 0.8f, 1.2f);
                }
            }
        }
        
        Spawn_Effect(data.slash_Effect, attack_Point);
        Debug.Log($"{data.weapon_Name} dealt {final_Damage} damage!");
    }
    
    void Warrior_Special()
    {
        float final_Damage = data.Get_Randomized_Base_Damage() * 1.5f;
        
        Collider[] hit_Enemies = Physics.OverlapSphere(transform.position, data.attack_Range, LayerMask.GetMask("Enemy"));
        foreach (Collider enemy in hit_Enemies)
        {
            Titanhorn_AI titanhorn = enemy.GetComponent<Titanhorn_AI>();
            if (titanhorn != null)
                titanhorn.TakeDamage((int)final_Damage);
        }
        
        Play_Sound(data.empowered_Attack_Sound);
        Debug.Log($"{data.weapon_Name} Whirlwind!");
    }
    
    void Ranger_Attack()
    {
        bool is_Enhanced = current_Enhanced_Ammo > 0;
        float final_Damage = is_Enhanced ? data.Get_Randomized_Empowered_Damage() : data.Get_Randomized_Base_Damage();
        float projectile_Speed = is_Enhanced ? data.projectile_Speed * 1.5f : data.projectile_Speed;
        
        if (is_Enhanced)
        {
            bool consume = Random.value > data.chance_To_Not_Consume_Ammo;
            if (consume) current_Enhanced_Ammo--;
        }
        
        if (data.projectile_Prefab != null && fire_Point != null)
        {
            GameObject projectile = Instantiate(data.projectile_Prefab, fire_Point.position, fire_Point.rotation);
            
            Slingshot_Projectile proj = projectile.GetComponent<Slingshot_Projectile>();
            if (proj != null)
            {
                proj.damage = final_Damage;
            }
            
            Rigidbody rb = projectile.GetComponent<Rigidbody>();
            if (rb != null)
                rb.linearVelocity = Camera.main.transform.forward * projectile_Speed;
        }
        
        Play_Sound(is_Enhanced && data.empowered_Attack_Sound != null ? data.empowered_Attack_Sound : data.attack_Sound);
        Spawn_Effect(data.slash_Effect, fire_Point);
        
        Debug.Log($"{data.weapon_Name} shot! Ammo: {current_Enhanced_Ammo}/{data.max_Enhanced_Ammo}");
    }
    
    IEnumerator Rapid_Fire()
    {
        for (int i = 0; i < 3; i++)
        {
            Ranger_Attack();
            yield return new WaitForSeconds(0.15f);
        }
    }
    
    void Mage_Attack(bool use_Empowered)
    {
        if (player_Mana == null) return;
        
        bool is_Below_Threshold = player_Mana.IsInSecondHalf();
        bool should_Use_Empowered = use_Empowered && is_Below_Threshold;
        
        float mana_Cost;
        GameObject projectile_Prefab;
        float projectile_Speed;
        GameObject cast_Effect;
        AudioClip cast_Sound;
        float final_Damage;
        
        if (should_Use_Empowered)
        {
            mana_Cost = data.empowered_Mana_Cost;
            final_Damage = data.Get_Randomized_Empowered_Damage();
            projectile_Prefab = data.empowered_Projectile_Prefab;
            projectile_Speed = data.empowered_Projectile_Speed;
            cast_Effect = data.empowered_Cast_Effect;
            cast_Sound = data.empowered_Cast_Sound;
            
            if (!player_Mana.SpendMana(mana_Cost))
            {
                Play_Sound(data.miss_Sound);
                return;
            }
            
            Execute_Empowered_Attack(final_Damage);
            Play_Sound(cast_Sound != null ? cast_Sound : data.attack_Sound);
            Spawn_Effect(cast_Effect, fire_Point);
            
            Debug.Log($"{data.weapon_Name} EMPOWERED attack!");
        }
        else
        {
            mana_Cost = data.normal_Mana_Cost;
            final_Damage = data.Get_Randomized_Base_Damage();
            projectile_Prefab = data.normal_Projectile_Prefab;
            projectile_Speed = data.normal_Projectile_Speed;
            cast_Effect = data.normal_Cast_Effect;
            cast_Sound = data.normal_Cast_Sound;
            
            if (!player_Mana.SpendMana(mana_Cost))
            {
                Play_Sound(data.miss_Sound);
                return;
            }
            
            if (projectile_Prefab != null && fire_Point != null)
            {
                GameObject projectile = Instantiate(projectile_Prefab, fire_Point.position, fire_Point.rotation);
                
                Slingshot_Projectile proj = projectile.GetComponent<Slingshot_Projectile>();
                if (proj != null)
                {
                    proj.damage = final_Damage;
                }
                
                Rigidbody rb = projectile.GetComponent<Rigidbody>();
                if (rb != null)
                    rb.linearVelocity = Camera.main.transform.forward * projectile_Speed;
            }
            
            Play_Sound(cast_Sound != null ? cast_Sound : data.attack_Sound);
            Spawn_Effect(cast_Effect, fire_Point);
            
            Debug.Log($"{data.weapon_Name} normal attack!");
        }
    }
    
    void Execute_Empowered_Attack(float damage)
    {
        switch (data.empowered_Attack_Type)
        {
            case Weapon_Data.Empowered_Attack_Type.Chain_Lightning:
                StartCoroutine(Chain_Lightning(damage));
                break;
            case Weapon_Data.Empowered_Attack_Type.Mana_Bomb:
                Mana_Bomb(damage);
                break;
            case Weapon_Data.Empowered_Attack_Type.Mana_Shield:
                Mana_Shield();
                break;
            case Weapon_Data.Empowered_Attack_Type.Arcane_Barrage:
                StartCoroutine(Arcane_Barrage(damage));
                break;
            case Weapon_Data.Empowered_Attack_Type.Homing_Missiles:
                Homing_Missiles(damage);
                break;
            case Weapon_Data.Empowered_Attack_Type.Frost_Nova:
                Frost_Nova(damage);
                break;
            case Weapon_Data.Empowered_Attack_Type.Life_Drain:
                Life_Drain(damage);
                break;
            case Weapon_Data.Empowered_Attack_Type.Summon_Arcane_Orb:
                Summon_Arcane_Orb(damage);
                break;
            case Weapon_Data.Empowered_Attack_Type.Teleport:
                Teleport_Spell();
                break;
            case Weapon_Data.Empowered_Attack_Type.Time_Slow:
                StartCoroutine(Time_Slow());
                break;
            case Weapon_Data.Empowered_Attack_Type.Mana_Vampire:
                Mana_Vampire(damage);
                break;
            default:
                if (data.empowered_Projectile_Prefab != null && fire_Point != null)
                {
                    GameObject projectile = Instantiate(data.empowered_Projectile_Prefab, fire_Point.position, fire_Point.rotation);
                    Slingshot_Projectile proj = projectile.GetComponent<Slingshot_Projectile>();
                    if (proj != null)
                    {
                        proj.damage = damage;
                    }
                    
                    Rigidbody rb = projectile.GetComponent<Rigidbody>();
                    if (rb != null)
                        rb.linearVelocity = Camera.main.transform.forward * data.empowered_Projectile_Speed;
                }
                break;
        }
    }
    
    IEnumerator Chain_Lightning(float damage)
    {
        Collider[] enemies = Physics.OverlapSphere(fire_Point.position, 20f, LayerMask.GetMask("Enemy"));
        if (enemies.Length == 0) yield break;
        
        Transform current_Target = enemies[0].transform;
        int jumps_Remaining = data.chain_Jumps;
        
        while (jumps_Remaining > 0 && current_Target != null)
        {
            Titanhorn_AI boss = current_Target.GetComponent<Titanhorn_AI>();
            if (boss != null)
                boss.TakeDamage((int)damage);
            
            float closest_Distance = Mathf.Infinity;
            Transform next_Target = null;
            
            Collider[] nearby_Enemies = Physics.OverlapSphere(current_Target.position, 10f, LayerMask.GetMask("Enemy"));
            foreach (Collider enemy in nearby_Enemies)
            {
                if (enemy.transform == current_Target) continue;
                float dist = Vector3.Distance(current_Target.position, enemy.transform.position);
                if (dist < closest_Distance)
                {
                    closest_Distance = dist;
                    next_Target = enemy.transform;
                }
            }
            
            current_Target = next_Target;
            jumps_Remaining--;
            yield return new WaitForSeconds(0.1f);
        }
    }
    
    void Mana_Bomb(float damage)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        Vector3 explosion_Point = fire_Point.position + Camera.main.transform.forward * 10f;
        
        if (Physics.Raycast(ray, out hit, 100f))
        {
            explosion_Point = hit.point;
        }
        
        Collider[] enemies = Physics.OverlapSphere(explosion_Point, data.explosion_Radius, LayerMask.GetMask("Enemy"));
        foreach (Collider enemy in enemies)
        {
            Titanhorn_AI boss = enemy.GetComponent<Titanhorn_AI>();
            if (boss != null)
                boss.TakeDamage((int)damage);
        }
        
        if (data.empowered_Cast_Effect != null)
        {
            GameObject effect = Instantiate(data.empowered_Cast_Effect, explosion_Point, Quaternion.identity);
            Destroy(effect, 1f);
        }
    }
    
    void Mana_Shield()
    {
        if (player_Mana == null || player_Health == null) return;
        
        float mana_To_Convert = Mathf.Min(player_Mana.GetCurrentMana(), 30f);
        player_Mana.SpendManaRaw(mana_To_Convert);
        player_Health.AddShield((int)mana_To_Convert);
        
        Debug.Log($"Mana Shield: Converted {mana_To_Convert} mana to shield!");
    }
    
    IEnumerator Arcane_Barrage(float damage)
    {
        for (int i = 0; i < data.arcane_Barrage_Count; i++)
        {
            if (data.normal_Projectile_Prefab != null && fire_Point != null)
            {
                Vector3 spread = new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(-0.2f, 0.2f), 0);
                GameObject projectile = Instantiate(data.normal_Projectile_Prefab, fire_Point.position, Quaternion.LookRotation(Camera.main.transform.forward + spread));
                Slingshot_Projectile proj = projectile.GetComponent<Slingshot_Projectile>();
                if (proj != null)
                {
                    proj.damage = damage;
                }
                
                Rigidbody rb = projectile.GetComponent<Rigidbody>();
                if (rb != null)
                    rb.linearVelocity = (Camera.main.transform.forward + spread).normalized * data.normal_Projectile_Speed;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }
    
    void Homing_Missiles(float damage)
    {
        Collider[] enemies = Physics.OverlapSphere(fire_Point.position, 30f, LayerMask.GetMask("Enemy"));
        if (enemies.Length == 0) return;
        
        Transform target = enemies[0].transform;
        
        if (data.empowered_Projectile_Prefab != null && fire_Point != null)
        {
            GameObject missile = Instantiate(data.empowered_Projectile_Prefab, fire_Point.position, Quaternion.identity);
            Rigidbody rb = missile.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 direction = (target.position - fire_Point.position).normalized;
                rb.linearVelocity = direction * data.empowered_Projectile_Speed;
            }
            
            Slingshot_Projectile proj = missile.GetComponent<Slingshot_Projectile>();
            if (proj != null)
                proj.damage = damage;
        }
    }
    
    void Frost_Nova(float damage)
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, 8f, LayerMask.GetMask("Enemy"));
        foreach (Collider enemy in enemies)
        {
            Titanhorn_AI boss = enemy.GetComponent<Titanhorn_AI>();
            if (boss != null)
                boss.TakeDamage((int)damage);
        }
        
        Spawn_Effect(data.empowered_Cast_Effect, transform);
    }
    
    void Life_Drain(float damage)
    {
        Collider[] enemies = Physics.OverlapSphere(fire_Point.position, 15f, LayerMask.GetMask("Enemy"));
        foreach (Collider enemy in enemies)
        {
            Titanhorn_AI boss = enemy.GetComponent<Titanhorn_AI>();
            if (boss != null)
            {
                boss.TakeDamage((int)damage);
                if (player_Health != null)
                {
                    int heal_Amount = Mathf.RoundToInt(damage * data.life_Steal_Percent);
                    player_Health.HealRaw(heal_Amount);
                }
            }
        }
    }
    
    void Summon_Arcane_Orb(float damage)
    {
        Debug.Log($"Summoned Arcane Orb that deals {damage} damage!");
    }
    
    void Teleport_Spell()
    {
        Transform player = transform.parent;
        if (player != null)
        {
            Vector3 teleport_Direction = Camera.main.transform.forward;
            player.position += teleport_Direction * 5f;
            Spawn_Effect(data.empowered_Cast_Effect, player);
        }
    }
    
    IEnumerator Time_Slow()
    {
        Time.timeScale = 0.5f;
        yield return new WaitForSecondsRealtime(3f);
        Time.timeScale = 1f;
    }
    
    void Mana_Vampire(float damage)
    {
        Collider[] enemies = Physics.OverlapSphere(fire_Point.position, 15f, LayerMask.GetMask("Enemy"));
        float total_Mana_Gained = 0;
        
        foreach (Collider enemy in enemies)
        {
            Titanhorn_AI boss = enemy.GetComponent<Titanhorn_AI>();
            if (boss != null)
            {
                boss.TakeDamage((int)damage);
                total_Mana_Gained += 5f;
            }
        }
        
        if (player_Mana != null)
            player_Mana.AddMana(total_Mana_Gained);
    }
    
    void Summoner_Attack()
    {
        if (player_Mana == null) return;
        
        if (!player_Mana.SpendMana(data.summon_Mana_Cost))
        {
            Play_Sound(data.miss_Sound);
            return;
        }
        
        if (data.minion_Prefab != null && spawn_Point != null)
        {
            GameObject minion = Instantiate(data.minion_Prefab, spawn_Point.position, Quaternion.identity);
            Hatchling_Minion minion_Script = minion.GetComponent<Hatchling_Minion>();
            if (minion_Script != null)
            {
                Hatchling_Staff staff = GetComponent<Hatchling_Staff>();
                if (staff == null)
                    staff = FindAnyObjectByType<Hatchling_Staff>();
                
                if (staff != null)
                {
                    float randomizedDamage = data.Get_Randomized_Base_Damage();
                    minion_Script.Initialize(staff, randomizedDamage, data.minion_Attack_Speed, 
                        data.minion_Move_Speed, data.minion_Follow_Range, data.minion_Attack_Range, 
                        data.minion_Max_Attacks_Before_Weaken, data.min_Damage_Multiplier, data.max_Damage_Multiplier);
                }
            }
        }
        
        Play_Sound(data.attack_Sound);
        Debug.Log($"{data.weapon_Name} summoned a minion!");
    }
    
    void Leech_Attack()
    {
        if (player_Health != null && player_Health.current_Health <= data.health_Cost)
        {
            Play_Sound(data.miss_Sound);
            return;
        }
        
        if (player_Health != null)
            player_Health.TakeDamage(data.health_Cost);
        
        float final_Damage = data.Get_Randomized_Base_Damage();
        
        if (attack_Point != null)
        {
            Collider[] hit_Enemies = Physics.OverlapBox(attack_Point.position, 
                new Vector3(data.leech_Attack_Width, data.leech_Attack_Height, data.leech_Attack_Range), 
                attack_Point.rotation, LayerMask.GetMask("Enemy"));
            
            bool hit_Something = false;
            foreach (Collider enemy in hit_Enemies)
            {
                Titanhorn_AI boss = enemy.GetComponent<Titanhorn_AI>();
                if (boss != null)
                {
                    boss.TakeDamage((int)final_Damage);
                    Play_Sound(data.hit_Sound, 0.8f, 1.2f);
                    hit_Something = true;
                    
                    if (player_Health != null)
                    {
                        player_Health.HealRaw(data.heal_Amount);
                        Play_Sound(data.empowered_Attack_Sound, 0.9f, 1.1f);
                    }
                }
            }
            
            if (!hit_Something)
                Play_Sound(data.miss_Sound);
        }
        
        Play_Sound(data.attack_Sound);
        Spawn_Effect(data.blood_Effect, attack_Point);
        
        Debug.Log($"{data.weapon_Name} drained for {final_Damage} damage!");
    }
    
    IEnumerator Blood_Rage()
    {
        float original_Damage = data.base_Damage;
        int original_Heal = data.heal_Amount;
        
        data.base_Damage *= 2;
        data.heal_Amount *= 2;
        
        yield return new WaitForSeconds(5f);
        
        data.base_Damage = original_Damage;
        data.heal_Amount = original_Heal;
        
        Debug.Log("Blood Rage ended!");
    }
    
    void Play_Sound(AudioClip clip, float pitch_Min = 0.9f, float pitch_Max = 1.1f)
    {
        if (clip != null && audio_Source != null)
        {
            audio_Source.pitch = Random.Range(pitch_Min, pitch_Max);
            audio_Source.PlayOneShot(clip);
            audio_Source.pitch = 1f;
        }
    }
    
    void Spawn_Effect(GameObject effect, Transform point)
    {
        if (effect != null)
        {
            Vector3 position = point != null ? point.position : transform.position;
            GameObject spawned = Instantiate(effect, position, Quaternion.identity);
            Destroy(spawned, 0.5f);
        }
    }
    
    public void Add_Enhanced_Ammo(int amount)
    {
        if (data != null && data.weapon_Class == Weapon_Data.Weapon_Class.Ranger)
        {
            current_Enhanced_Ammo = Mathf.Min(current_Enhanced_Ammo + amount, data.max_Enhanced_Ammo);
        }
    }
    
    public int Get_Current_Ammo() => current_Enhanced_Ammo;
    public void Set_Current_Ammo(int ammo) => current_Enhanced_Ammo = Mathf.Clamp(ammo, 0, data?.max_Enhanced_Ammo ?? 0);
    public string Get_Weapon_Name() => data?.weapon_Name ?? "Unknown";
    public Sprite Get_Weapon_Icon() => data?.weapon_Icon;
}