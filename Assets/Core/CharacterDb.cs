using System.Collections.Generic;

namespace Core
{
    public class EffectDef
    {
        public EffectKind Kind;

        // Damage
        public float Multiplier = 1f;   // nhân với damage gốc
        public int Hits = 1;            // số đòn
        public bool ForceCrit;          // bạo chắc chắn
        public float ExtraHitChance;    // xác suất ra thêm 1 đòn (Gấu)
        public bool MoiLuot;            // đánh lại ở cuối mỗi round cho tới hết trận (Sói)
        public bool XuyenGiap;          // true: không trừ giáp

        // BuffStat
        public Stat Stat;
        public float Amount;            // 0.8 = +80%
        public bool TheoGoc;            // true: Amount x giá trị gốc (giáp); false: cộng điểm %
        public int Turns;               // 0 = chưa chốt thời hạn
        public bool ChiKhiKhongCoCon;   // chỉ áp dụng khi không có quokka con

        // GainCrystal
        public int Crystals;

        // Summon
        public int Count;               // số con tạo ra
        public int MaxCount;            // 0 = đúng Count; lớn hơn Count = ngẫu nhiên Count..MaxCount
        public float DamageRatio;       // damage của con = tỉ lệ x damage chủ
        public float HpRatio;           // máu của con = tỉ lệ x máu chủ
        public bool MoiNhu;             // con làm mồi nhử (Quokka)
    }

    public class SkillDef
    {
        public SkillId Id;
        public int CrystalCost;
        public EffectDef[] Effects;
    }

    public class PassiveDef
    {
        public PassiveId Id;
        public PassiveTrigger Trigger;
        public float Threshold;         // HpDuoi: 0.3 = dưới 30% HP
        public float Chance = 1f;       // 1 = luôn kích hoạt
        public float DamageShare;       // phần sát thương sói già gánh (0.4 = 40%)
        public float ChanceKhiHpThap;   // 0 = không dùng (Sói: tỉ lệ khi HP dưới Threshold)
        public EffectDef[] Effects;
    }

    public class AnimalDef
    {
        public AnimalId Id;
        public int MaxHp, Damage, Giap;
        public float Ne, TiLeBao, SatThuongBao;
        public SkillDef[] Skills;       // [0] thường, [1] skill, [2] ulti
        public PassiveDef[] Passives;
    }

    // Bộ số thử nghiệm dùng chung, đổi ở đây là đổi cả 5 con
    public static class BaseStats
    {
        public const int MaxHp = 500;
        public const int Damage = 80;
        public const int Giap = 100;
        public const float Ne = 0.2f;
        public const float TiLeBao = 0.5f;
        public const float SatThuongBao = 1.0f;
    }

    public static class CharacterDb
    {
        static readonly Dictionary<AnimalId, AnimalDef> db = Build();

        public static AnimalDef Get(AnimalId id) { return db[id]; }

        static Dictionary<AnimalId, AnimalDef> Build()
        {
            var d = new Dictionary<AnimalId, AnimalDef>();
            Add(d, CaSau());
            Add(d, BaoDom());
            Add(d, GauXam());
            Add(d, Soi());
            Add(d, Quokka());
            return d;
        }

        static void Add(Dictionary<AnimalId, AnimalDef> d, AnimalDef a) { d[a.Id] = a; }

        // ---------- Hàm tạo nhanh cho gọn ----------

        static EffectDef Dmg(float mult = 1f, int hits = 1, bool forceCrit = false,
                             float extraHitChance = 0f, bool moiLuot = false, bool xuyenGiap = false)
        {
            return new EffectDef
            {
                Kind = EffectKind.Damage,
                Multiplier = mult,
                Hits = hits,
                ForceCrit = forceCrit,
                ExtraHitChance = extraHitChance,
                MoiLuot = moiLuot,
                XuyenGiap = xuyenGiap
            };
        }

        static EffectDef Buff(Stat stat, float amount, bool theoGoc = false,
                              int turns = 0, bool chiKhiKhongCoCon = false)
        {
            return new EffectDef
            {
                Kind = EffectKind.BuffStat,
                Stat = stat,
                Amount = amount,
                TheoGoc = theoGoc,
                Turns = turns,
                ChiKhiKhongCoCon = chiKhiKhongCoCon
            };
        }

        static EffectDef Crystal(int n)
        {
            return new EffectDef { Kind = EffectKind.GainCrystal, Crystals = n };
        }

        static EffectDef Summon(int count, int maxCount = 0, float damageRatio = 0f,
                                float hpRatio = 0f, bool moiNhu = false)
        {
            return new EffectDef
            {
                Kind = EffectKind.Summon,
                Count = count,
                MaxCount = maxCount,
                DamageRatio = damageRatio,
                HpRatio = hpRatio,
                MoiNhu = moiNhu
            };
        }

        static SkillDef Skill(SkillId id, int cost, params EffectDef[] effects)
        {
            return new SkillDef { Id = id, CrystalCost = cost, Effects = effects };
        }

        // Lấy bộ số chung, con nào cần số riêng thì ghi đè sau khi tạo
        static AnimalDef Make(AnimalId id, SkillDef[] skills, PassiveDef[] passives)
        {
            return new AnimalDef
            {
                Id = id,
                MaxHp = BaseStats.MaxHp,
                Damage = BaseStats.Damage,
                Giap = BaseStats.Giap,
                Ne = BaseStats.Ne,
                TiLeBao = BaseStats.TiLeBao,
                SatThuongBao = BaseStats.SatThuongBao,
                Skills = skills,
                Passives = passives
            };
        }

        // ---------- 5 con thú ----------

        static AnimalDef CaSau()
        {
            return Make(AnimalId.CaSau,
                new[]
                {
                    Skill(SkillId.Xe, 0, Dmg()),
                    Skill(SkillId.CuongHoaGiap, 2, Buff(Stat.Giap, 0.8f, theoGoc: true, turns: 3)),
                    Skill(SkillId.CuXoayTuThan, 3,
                        Dmg(hits: 3),
                        Buff(Stat.Giap, 0.2f, theoGoc: true, turns: 3))
                },
                new[]
                {
                    new PassiveDef
                    {
                        Id = PassiveId.CanhGiac,
                        Trigger = PassiveTrigger.HpDuoi, Threshold = 0.3f,
                        Effects = new[]
                        {
                            Buff(Stat.Giap, 0.5f, theoGoc: true),
                            Buff(Stat.Ne, 0.1f)
                        }
                    }
                });
        }

        static AnimalDef BaoDom()
        {
            return Make(AnimalId.BaoDom,
                new[]
                {
                    Skill(SkillId.Vo, 0, Dmg()),
                    Skill(SkillId.SanMoi, 2,
                        Buff(Stat.Ne, 0.5f, turns: 2),
                        Buff(Stat.TiLeBao, 0.2f, turns: 2)),
                    Skill(SkillId.CanXuyenSo, 3, Dmg(forceCrit: true))
                },
                new[]
                {
                    new PassiveDef
                    {
                        Id = PassiveId.SanMoiBaoKich,
                        Trigger = PassiveTrigger.DungSkill, Chance = 0.2f,
                        Effects = new[] { Buff(Stat.TiLeBao, 0.3f,turns: 2) }
                    },
                    new PassiveDef
                    {
                        Id = PassiveId.HoangSo,
                        Trigger = PassiveTrigger.HpDuoi, Threshold = 0.3f,
                        Effects = new[]
                        {
                            Buff(Stat.TiLeBao, -0.4f),
                            Buff(Stat.Ne, 0.5f)
                        }
                    }
                });
        }

        static AnimalDef GauXam()
        {
            return Make(AnimalId.GauXam,
                new[]
                {
                    Skill(SkillId.Tat, 1, Dmg(extraHitChance: 0.4f)),
                    Skill(SkillId.AnSashimi, 3, Crystal(6)),
                    Skill(SkillId.CuongNo, 4,
                        Buff(Stat.SatThuongBao, 0.5f, turns: 3),
                        Buff(Stat.TiLeDoiDon, 0.3f, turns: 2))
                },
                new[]
                {
                    new PassiveDef
                    {
                        Id = PassiveId.BaoTat,
                        Trigger = PassiveTrigger.DungUlti, Chance = 0.15f,
                        Effects = new[] { Dmg() }   // thêm 1 tát
                    }
                });
        }

        static AnimalDef Soi()
        {
            return Make(AnimalId.Soi,
                new[]
                {
                    Skill(SkillId.Can, 0, Dmg()),
                    // Sói tiên phong đánh 20% damage, xuyên giáp, cuối mỗi round cho tới hết trận
                    Skill(SkillId.ChienThuat, 2, Dmg(mult: 0.2f, moiLuot: true, xuyenGiap: true)),
                    // Cả 5 con cùng đánh: sói chính 100%, 4 sói phụ mỗi con 50%, xong thì sói phụ biến mất
                    Skill(SkillId.DanhHoiDong, 3, Dmg(), Dmg(mult: 0.5f, hits: 4))
                },
                new[]
                {
                    // Sói (1): 25% sói già xuất hiện, gánh 40% sát thương của đòn
                     new PassiveDef
                    {
                        Id = PassiveId.LaChanBayDan,
                        Trigger = PassiveTrigger.None,
                        Chance = 0.25f,
                        DamageShare = 0.4f,
                        Effects = new EffectDef[0]
                    },
                    // Sói (2): HP < 20% thì sói già (khi xuất hiện) gánh 70% thay vì 40%
                    new PassiveDef
                    {
                        Id = PassiveId.LaChanBayDanHpThap,
                        Trigger = PassiveTrigger.HpDuoi, Threshold = 0.2f,
                        DamageShare = 0.7f,
                        Effects = new EffectDef[0]
                    }
                });
        }

        static AnimalDef Quokka()
        {
            return Make(AnimalId.Quokka,
                new[]
                {
                    Skill(SkillId.NemDa, 0, Dmg()),
                    // Tạo 1 hoặc 2 quokka con dự bị trong túi
                    Skill(SkillId.SinhSan, 2, Summon(1, maxCount: 2)),
                    // Ném con làm mồi nhử (máu = 50% mẹ); không có con thì +30% né
                    Skill(SkillId.DaiNghiaDietThan, 3,
                        Summon(1, hpRatio: 0.5f, moiNhu: true),
                        Buff(Stat.Ne, 0.3f, turns: 2, chiKhiKhongCoCon: true))
                },
                new[]
                {
                    // Đổi quokka con đang đứng sân (hồi full HP), Rules xử lý theo PassiveId
                    // Không có quokka con đứng sân thì +20% né
                    new PassiveDef
                    {
                        Id = PassiveId.TheThan,
                        Trigger = PassiveTrigger.None,
                        Chance = 0.1f,   // giả định "10" nghĩa là 10%, cần bạn xác nhận
                        Effects = new[] { Buff(Stat.Ne, 0.2f, chiKhiKhongCoCon: true) }
                    }
                });
        }
    }
}