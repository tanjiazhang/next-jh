using System.Collections.Generic;
using SweetPotato;

public static class LocalStringArray
{
	public static Dictionary<AttriType, string> AttriTipDic;

	public static List<string> achieveNames;

	public static List<string> achieveTogNames;

	public static List<string> bagtipsorts;

	public static List<string> bagtiplevels;

	public static List<string> bagtiptags;

	public static List<string> bagtiptags2;

	public static Dictionary<int, List<string>> bagtipFilterTitleTypeOfNameDic2;

	public static Dictionary<int, List<string>> bagtipFilterTitleTypeOfNameDic3;

	public static Dictionary<int, List<string>> bagtipFilterTitleTypeOfNameDic;

	public static List<string> cardnames;

	public static string[] chuanwennameColor;

	public static List<string> facelist;

	public static List<string> facelist2;

	public static List<string> qualityColorNames;

	public static Dictionary<int, string> huanshantitles;

	public static Dictionary<AttriType, List<string>> attritipdics;

	public static List<string> interacttitles;

	public static List<string> interacttitles_suoyao;

	public static List<string> taolunames;

	public static List<string> jingmaititles;

	public static List<string> lianzhaotaolu_DropdownOptions;

	public static string[] mailgroupTitles;

	public static Dictionary<int, string> fubennanduDesDic;

	public static List<string> qingloutitles;

	public static List<string> qingloutags;

	public static List<string> relationNames;

	public static string[,] m_HaoGanDes;

	public static List<string> zhongmenlevels;

	public static List<string> zhongmenchangcis;

	public static string[] m_AttrName;

	public static string[] JingJieMiaoShu;

	public static List<string> TIAN_GAN;

	public static string[] m_StarStr;

	public static List<string> DI_ZHI;

	public static string[] LUNAR;

	public static string[] LUNARDAY;

	public static string[] TERMS;

	public static string[] menpaiNameList;

	public static Dictionary<string, string> bagTypeName;

	public static Dictionary<TAOLU_TYPE, string> taoluDes;

	public static string[] FabricationDes;

	public static Dictionary<string, string> livingTypeDes;

	public static Dictionary<string, string> miscValue3Des;

	public static string[] GameMode;

	public static Dictionary<int, List<string>> FilterTitleTypeOfNameDic;

	public static string[] BALDRIC_DES;

	public static string[] ARMOR_DES;

	public static string[] WEAPON_DES;

	public static string[] playerNames_DangMo;

	public static string[] playerNames;

	public static string[] INTERACT_STR;

	public static List<string> m_FirstName;

	public static string[] MartialDes;

	public static string[] RarityDes;

	public static string[] LevelDes;

	public static string[] QualityDes;

	public static string[] achieveTitle;

	public static string[] faceTitleDes;

	public static List<string> faceSubTitleDes;

	public static List<string> menpaiAttriTypes;

	public static List<string> menpaiWorkTypes;

	public static List<string> menpaiQuestGroupTypes;

	public static List<string> menpaiBuildTypes;

	public static List<string> jailInteractTypes;

	public static List<string> Months;

	public static List<string> dazuoMonths;

	public static List<string> dazuoDays;

	public static void Init()
	{
		AttriTipDic = new Dictionary<AttriType, string>
		{
			{
				AttriType.FieldHp,
				LocalString.AttriTipDic_Hp
			},
			{
				AttriType.HpMax,
				LocalString.AttriTipDic_Hp
			},
			{
				AttriType.FieldMp,
				LocalString.AttriTipDic_Mp
			},
			{
				AttriType.MpMax,
				LocalString.AttriTipDic_Mp
			},
			{
				AttriType.WaiAttack,
				LocalString.AttriTipDic_WaiAttack
			},
			{
				AttriType.NeiAttack,
				LocalString.AttriTipDic_WaiAttack
			},
			{
				AttriType.WaiDefence,
				LocalString.AttriTipDic_WaiDefence
			},
			{
				AttriType.NeiDefence,
				LocalString.AttriTipDic_NeiDefence
			},
			{
				AttriType.Hit,
				LocalString.AttriTipDic_Hit
			},
			{
				AttriType.Dodge,
				LocalString.AttriTipDic_Dodge
			},
			{
				AttriType.ZhuXin,
				LocalString.AttriTipDic_ZhuXin
			},
			{
				AttriType.YuXin,
				LocalString.AttriTipDic_YuXin
			},
			{
				AttriType.YaoHai,
				LocalString.AttriTipDic_YaoHai
			},
			{
				AttriType.HuaJie,
				LocalString.AttriTipDic_HuaJie
			},
			{
				AttriType.Yin,
				LocalString.AttriTipDic_Yin
			},
			{
				AttriType.Yang,
				LocalString.AttriTipDic_Yang
			},
			{
				AttriType.Gang,
				LocalString.AttriTipDic_Gang
			},
			{
				AttriType.Rou,
				LocalString.AttriTipDic_Rou
			},
			{
				AttriType.Du,
				LocalString.AttriTipDic_Du
			},
			{
				AttriType.QingGongMax,
				LocalString.AttriTipDic_QingGongMax
			},
			{
				AttriType.FieldQingGong,
				LocalString.AttriTipDic_QingGongMax
			},
			{
				AttriType.QingGongPoint,
				LocalString.AttriTipDic_QingGongMax
			},
			{
				AttriType.WuXing,
				LocalString.AttriTipDic_WuXing
			},
			{
				AttriType.YuanQi,
				LocalString.AttriTipDic_YuanQi
			},
			{
				AttriType.GenGu,
				LocalString.AttriTipDic_GenGu
			},
			{
				AttriType.JinGu,
				LocalString.AttriTipDic_JinGu
			},
			{
				AttriType.NeiXi,
				LocalString.AttriTipDic_NeiXi
			},
			{
				AttriType.TiPo,
				LocalString.AttriTipDic_TiPo
			},
			{
				AttriType.JingShen,
				LocalString.AttriTipDic_JingShen
			},
			{
				AttriType.ShenFa,
				LocalString.AttriTipDic_ShenFa
			},
			{
				AttriType.ZhuanZhu,
				LocalString.AttriTipDic_ZhuanZhu
			},
			{
				AttriType.FuQi,
				LocalString.AttriTipDic_FuQi
			},
			{
				AttriType.RongMao,
				LocalString.AttriTipDic_RongMao
			},
			{
				AttriType.KouCai,
				LocalString.AttriTipDic_KouCai
			},
			{
				AttriType.ShangDao,
				LocalString.AttriTipDic_ShangDao
			},
			{
				AttriType.DanShi,
				LocalString.AttriTipDic_DanShi
			},
			{
				AttriType.XiuYang,
				LocalString.AttriTipDic_XiuYang
			},
			{
				AttriType.JianRen,
				LocalString.AttriTipDic_JianRen
			},
			{
				AttriType.HaoShuang,
				LocalString.AttriTipDic_HaoShuang
			},
			{
				AttriType.DaoFa,
				LocalString.AttriTipDic_DaoFa
			},
			{
				AttriType.JianShu,
				LocalString.AttriTipDic_JianShu
			},
			{
				AttriType.BoJi,
				LocalString.AttriTipDic_BoJi
			},
			{
				AttriType.QiangGun,
				LocalString.AttriTipDic_QiangGun
			},
			{
				AttriType.Anqi,
				LocalString.AttriTipDic_Anqi
			},
			{
				AttriType.BinXue,
				LocalString.AttriTipDic_BinXue
			},
			{
				AttriType.GuiXue,
				LocalString.AttriTipDic_GuiXue
			},
			{
				AttriType.DaoXue,
				LocalString.AttriTipDic_DaoXue
			},
			{
				AttriType.FoXue,
				LocalString.AttriTipDic_FoXue
			},
			{
				AttriType.RuXue,
				LocalString.AttriTipDic_RuXue
			},
			{
				AttriType.MoXue,
				LocalString.AttriTipDic_MoXue
			},
			{
				AttriType.MoFaXue,
				LocalString.AttriTipDic_MoFaXue
			},
			{
				AttriType.NongXue,
				LocalString.AttriTipDic_NongXue
			},
			{
				AttriType.LianDan,
				LocalString.AttriTipDic_LianDan
			},
			{
				AttriType.LianQi,
				LocalString.AttriTipDic_LianQi
			},
			{
				AttriType.QiaoShou,
				LocalString.AttriTipDic_QiaoShou
			},
			{
				AttriType.FengRen,
				LocalString.AttriTipDic_FengRen
			},
			{
				AttriType.NiangJiu,
				LocalString.AttriTipDic_NiangJiu
			},
			{
				AttriType.PenRen,
				LocalString.AttriTipDic_PenRen
			},
			{
				AttriType.QinYi,
				LocalString.AttriTipDic_QinYi
			},
			{
				AttriType.QiYi,
				LocalString.AttriTipDic_QiYi
			},
			{
				AttriType.ShuFa,
				LocalString.AttriTipDic_ShuFa
			},
			{
				AttriType.HuaDao,
				LocalString.AttriTipDic_HuaDao
			},
			{
				AttriType.JiuLiang,
				LocalString.AttriTipDic_JiuLiang
			},
			{
				AttriType.ChuiDiao,
				LocalString.AttriTipDic_ChuiDiao
			}
		};
		achieveNames = new List<string>
		{
			LocalString.wumingxiaozu,
			LocalString.chuchumaolu,
			LocalString.jianghushaoxia,
			LocalString.mingdongyifang,
			LocalString.haojietianjiao,
			LocalString.jingjieName_8,
			LocalString.shijianjueding,
			LocalString.wulinshenhua
		};
		achieveTogNames = new List<string>
		{
			LocalString.zhuxian,
			LocalString.zhixian,
			LocalString.qiyu,
			LocalString.zhizuo,
			LocalString.jinjie,
			LocalString.sousuo,
			LocalString.niangzao,
			LocalString.Wuxue,
			LocalString.chengzhang,
			LocalString.tiaozhan,
			LocalString.Shenbing,
			LocalString.Menpai,
			LocalString.shufa
		};
		bagtipsorts = new List<string>
		{
			LocalString.defaultsort,
			LocalString.ascend,
			LocalString.descend
		};
		bagtiplevels = new List<string>
		{
			LocalString.level_all,
			LocalString.itemRarity_1,
			LocalString.itemRarity_2,
			LocalString.itemRarity_3,
			LocalString.itemRarity_4,
			LocalString.itemRarity_5,
			LocalString.itemRarity_6,
			LocalString.itemRarity_7
		};
		bagtiptags = new List<string>
		{
			LocalString.title_all,
			LocalString.tags_dianji,
			LocalString.tags_xiulian,
			LocalString.tags_zhuangbei,
			LocalString.tags_xiaohao,
			LocalString.tags_cailiao,
			LocalString.tags_other
		};
		bagtiptags2 = new List<string>
		{
			LocalString.title_all,
			LocalString.tags_dianji,
			LocalString.tags_xiulian,
			LocalString.tags_zhuangbei,
			LocalString.tags_xiaohao,
			LocalString.tags_cailiao,
			LocalString.tags_waiguan,
			LocalString.tags_other
		};
		bagtipFilterTitleTypeOfNameDic2 = new Dictionary<int, List<string>>
		{
			{
				0,
				new List<string> { LocalString.allthings }
			},
			{
				1,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_miji,
					LocalString.title_mifa,
					LocalString.title_zaoyishu,
					LocalString.title_huajingjuan,
					LocalString.title_peifang
				}
			},
			{
				2,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_huailinzhu,
					LocalString.title_jingmaitu,
					LocalString.title_tiangongtu,
					LocalString.title_xiulianxiangguan
				}
			},
			{
				3,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_wuqi,
					LocalString.title_fangju,
					LocalString.title_shipin
				}
			},
			{
				4,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_danyao,
					LocalString.title_shiwu,
					LocalString.title_jiu,
					LocalString.attriName_anqi
				}
			},
			{
				5,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_caijiwu,
					LocalString.quality_2,
					LocalString.title_tesu,
					LocalString.title_liwu
				}
			},
			{
				7,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_renwu,
					LocalString.title_chushi,
					LocalString.title_shenghuo
				}
			}
		};
		bagtipFilterTitleTypeOfNameDic3 = new Dictionary<int, List<string>>
		{
			{
				0,
				new List<string> { LocalString.allthings }
			},
			{
				1,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_miji,
					LocalString.title_mifa,
					LocalString.title_zaoyishu,
					LocalString.title_huajingjuan,
					LocalString.title_peifang
				}
			},
			{
				2,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_huailinzhu,
					LocalString.title_jingmaitu,
					LocalString.title_tiangongtu,
					LocalString.title_xiulianxiangguan
				}
			},
			{
				3,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_wuqi,
					LocalString.title_fangju,
					LocalString.title_shipin
				}
			},
			{
				4,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_danyao,
					LocalString.title_shiwu,
					LocalString.title_jiu,
					LocalString.attriName_anqi
				}
			},
			{
				5,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_caijiwu,
					LocalString.quality_2,
					LocalString.title_tesu,
					LocalString.title_liwu
				}
			},
			{
				6,
				new List<string>
				{
					LocalString.title_all,
					LocalString.title_renwu,
					LocalString.title_chushi,
					LocalString.title_shenghuo,
					LocalString.title_tesu
				}
			}
		};
		bagtipFilterTitleTypeOfNameDic = new Dictionary<int, List<string>>
		{
			{
				0,
				new List<string> { LocalString.allthings }
			},
			{
				1,
				new List<string>
				{
					LocalString.title_miji,
					LocalString.title_mifa,
					LocalString.title_zaoyishu,
					LocalString.title_huajingjuan,
					LocalString.title_peifang
				}
			},
			{
				2,
				new List<string>
				{
					LocalString.title_huailinzhu,
					LocalString.title_jingmaitu,
					LocalString.title_tiangongtu,
					LocalString.title_xiulianxiangguan
				}
			},
			{
				3,
				new List<string>
				{
					LocalString.title_wuqi,
					LocalString.title_fangju,
					LocalString.title_shipin
				}
			},
			{
				4,
				new List<string>
				{
					LocalString.title_danyao,
					LocalString.title_shiwu,
					LocalString.title_jiu,
					LocalString.attriName_anqi
				}
			},
			{
				5,
				new List<string>
				{
					LocalString.title_caijiwu,
					LocalString.quality_2,
					LocalString.title_tesu,
					LocalString.title_liwu
				}
			},
			{
				6,
				new List<string>
				{
					LocalString.title_renwu,
					LocalString.title_chushi,
					LocalString.title_shenghuo,
					LocalString.title_tesu
				}
			}
		};
		cardnames = new List<string>
		{
			LocalString.card_1,
			LocalString.card_2,
			LocalString.card_3,
			LocalString.card_4,
			LocalString.card_5,
			LocalString.card_6,
			LocalString.card_7,
			LocalString.card_8,
			LocalString.card_9,
			LocalString.card_10,
			LocalString.card_11,
			LocalString.card_12
		};
		chuanwennameColor = new string[4]
		{
			LocalString.chuanwen_1,
			LocalString.chuanwen_2,
			LocalString.chuanwen_3,
			LocalString.chuanwen_4
		};
		facelist = new List<string>
		{
			LocalString.face_1,
			LocalString.face_2
		};
		facelist2 = new List<string>
		{
			LocalString.face_3,
			LocalString.face_4,
			LocalString.face_5
		};
		qualityColorNames = new List<string>
		{
			LocalString.qualityColor_1,
			LocalString.qualityColor_2,
			LocalString.qualityColor_3,
			LocalString.qualityColor_4,
			LocalString.qualityColor_5,
			LocalString.qualityColor_6,
			LocalString.qualityColor_7
		};
		huanshantitles = new Dictionary<int, string>
		{
			{
				20,
				LocalString.huashan_1
			},
			{
				40,
				LocalString.chuchumaolu
			},
			{
				60,
				LocalString.huashan_3
			},
			{
				80,
				LocalString.huashan_4
			},
			{
				100,
				LocalString.huashan_5
			},
			{
				150,
				LocalString.huashan_6
			},
			{
				200,
				LocalString.huashan_7
			},
			{
				500,
				LocalString.huashan_8
			},
			{
				1000,
				LocalString.huashan_9
			},
			{
				int.MaxValue,
				LocalString.huashan_10
			}
		};
		attritipdics = new Dictionary<AttriType, List<string>>
		{
			{
				AttriType.GenGu,
				new List<string>
				{
					LocalString.attritip_gengu_1,
					LocalString.attritip_gengu_2
				}
			},
			{
				AttriType.JinGu,
				new List<string>
				{
					LocalString.attritip_jingu_1,
					LocalString.attritip_jingu_2
				}
			},
			{
				AttriType.NeiXi,
				new List<string>
				{
					LocalString.attritip_neixi_1,
					LocalString.attritip_neixi_2
				}
			},
			{
				AttriType.TiPo,
				new List<string>
				{
					LocalString.attritip_tipo_1,
					LocalString.attritip_tipo_2
				}
			},
			{
				AttriType.ShenFa,
				new List<string>
				{
					LocalString.attritip_shenfa_1,
					LocalString.attritip_shenfa_2
				}
			},
			{
				AttriType.YuanQi,
				new List<string> { LocalString.attritip_yuanqi_1 }
			},
			{
				AttriType.JingShen,
				new List<string> { LocalString.attritip_yuanqi_1 }
			},
			{
				AttriType.ZhuanZhu,
				new List<string> { LocalString.attritip_zhuanzhu_1 }
			}
		};
		interacttitles = new List<string>
		{
			LocalString.interacttitle_1,
			LocalString.interacttitle_2,
			LocalString.title_liwu,
			LocalString.peishi
		};
		interacttitles_suoyao = new List<string>
		{
			LocalString.title_all,
			LocalString.title_fangju,
			LocalString.title_wuqi,
			LocalString.peishi,
			LocalString.interacttitle_1,
			LocalString.tags_cailiao,
			LocalString.item,
			LocalString.title_miji,
			LocalString.title_liwu,
			LocalString.interacttitle_13
		};
		taolunames = new List<string>
		{
			LocalString.taolu_1,
			LocalString.attriName_daofa,
			LocalString.attriName_qianggun,
			LocalString.attriName_boji,
			LocalString.tongyong
		};
		jingmaititles = new List<string>
		{
			LocalString.item,
			LocalString.title_danyao,
			LocalString.mijuan
		};
		lianzhaotaolu_DropdownOptions = new List<string>
		{
			LocalString.Taolu_1,
			LocalString.Taolu_2,
			LocalString.Taolu_3,
			LocalString.Taolu_4,
			LocalString.Taolu_5
		};
		mailgroupTitles = new string[4]
		{
			LocalString.title_all,
			LocalString.Jianghu,
			LocalString.Xinyou,
			LocalString.unRead
		};
		fubennanduDesDic = new Dictionary<int, string>
		{
			{
				-2,
				LocalString.fubenanndu_1
			},
			{
				-1,
				LocalString.difficult
			},
			{
				0,
				LocalString.quality_2
			},
			{
				1,
				LocalString.easy
			},
			{
				2,
				LocalString.fubenanndu_5
			}
		};
		qingloutitles = new List<string>
		{
			LocalString.qingloutitle_1,
			LocalString.qingloutitle_2,
			LocalString.qingloutitle_3,
			LocalString.qingloutitle_4,
			LocalString.qingloutitle_5,
			LocalString.qingloutitle_6,
			LocalString.qingloutitle_7,
			LocalString.qingloutitle_8,
			LocalString.qingloutitle_9,
			LocalString.qingloutitle_10,
			LocalString.qingloutitle_11,
			LocalString.qingloutitle_12
		};
		qingloutags = new List<string>
		{
			LocalString.qingloutag_1,
			LocalString.qingloutag_2,
			LocalString.qingloutag_3,
			LocalString.qingloutag_4,
			LocalString.qingloutag_5,
			LocalString.qingloutag_6,
			LocalString.qingloutag_7,
			LocalString.qingloutag_8,
			LocalString.qingloutag_9,
			LocalString.qingloutag_10,
			LocalString.qingloutag_11,
			LocalString.qingloutag_12
		};
		relationNames = new List<string>
		{
			LocalString.relationName_1,
			LocalString.relationName_2,
			LocalString.relationName_3,
			LocalString.relationName_4,
			LocalString.relationName_5,
			LocalString.relationName_6,
			LocalString.relationName_7,
			LocalString.relationName_8,
			LocalString.relationName_9,
			LocalString.relationName_10,
			LocalString.relationName_11
		};
		m_HaoGanDes = new string[2, 5]
		{
			{
				LocalString.haogandes_1,
				LocalString.haogandes_2,
				LocalString.haogandes_3,
				LocalString.haogandes_4,
				LocalString.haogandes_5
			},
			{
				LocalString.haogandes_1,
				LocalString.haogandes_6,
				LocalString.haogandes_7,
				LocalString.haogandes_8,
				LocalString.haogandes_9
			}
		};
		zhongmenlevels = new List<string>
		{
			LocalString.waimen,
			LocalString.neimen,
			LocalString.guanmen,
			LocalString.qinchuan
		};
		zhongmenchangcis = new List<string>
		{
			LocalString.changci_chusai,
			LocalString.changci_fusai,
			LocalString.changci_banjuesai,
			LocalString.changci_juesai,
			LocalString.changci_jiasai
		};
		m_AttrName = new string[96]
		{
			LocalString.attriName_qixue,
			LocalString.attriName_zhenqi,
			LocalString.attriName_currenthp,
			LocalString.attriName_currentmp,
			LocalString.attriName_yuanqi,
			LocalString.attriName_gengu,
			LocalString.attriName_lidao,
			LocalString.attriName_neili,
			LocalString.attriName_tipo,
			LocalString.attriName_jingshen,
			LocalString.attriName_shenfa,
			LocalString.attriName_zhuanzhu,
			LocalString.attriName_fuqi,
			LocalString.attriName_rongmao,
			LocalString.attriName_koucai,
			LocalString.attriName_shangdao,
			LocalString.attriName_danshi,
			LocalString.attriName_xiuyang,
			LocalString.attriName_jianren,
			LocalString.attriName_haoshuang,
			LocalString.attriName_waigong,
			LocalString.attriName_neigong,
			LocalString.attriName_waifang,
			LocalString.attriName_neifang,
			LocalString.attriName_zhuxin,
			LocalString.attriName_yuxin,
			LocalString.attriName_yaohai,
			LocalString.attriName_huajie,
			LocalString.attriName_yin,
			LocalString.attriName_yang,
			LocalString.attriName_gang,
			LocalString.attriName_rou,
			LocalString.attriName_du,
			LocalString.attriName_qinggongzhi,
			LocalString.attriName_daofa,
			LocalString.attriName_jianshu,
			LocalString.attriName_boji,
			LocalString.attriName_qianggun,
			LocalString.attriName_anqi,
			LocalString.attriName_qishu,
			LocalString.attriName_yidao,
			LocalString.attriName_duji,
			LocalString.attriName_daoxue,
			LocalString.attriName_foxue,
			LocalString.attriName_ruxue,
			LocalString.attriName_bingdao,
			LocalString.attriName_moxue,
			LocalString.attriName_guici,
			LocalString.attriName_moxve,
			LocalString.attriName_nongxue,
			LocalString.attriName_liandao,
			LocalString.attriName_lianqi,
			LocalString.attriName_qiaoshou,
			LocalString.attriName_fengren,
			LocalString.attriName_niangjiu,
			LocalString.attriName_cook,
			LocalString.attriName_biankuang,
			LocalString.attriName_nongshi,
			LocalString.attriName_qinyi,
			LocalString.attriName_qiyi,
			LocalString.attriName_shufa,
			LocalString.attriName_huadao,
			LocalString.attriName_jiuliang,
			LocalString.attriName_fish,
			LocalString.attriName_hunt,
			LocalString.attriName_plant,
			LocalString.attriName_weiwang,
			LocalString.attriName_daode,
			LocalString.attriName_tongqian,
			LocalString.attriName_xiuwei,
			LocalString.attriName_ganwu,
			LocalString.attriName_zhengxie,
			LocalString.attriName_level,
			LocalString.attriName_wuxing,
			LocalString.attriName_minzhong,
			LocalString.attriName_shanbi,
			LocalString.attriName_huixin,
			LocalString.attriName_fanji,
			LocalString.attriName_lianji,
			LocalString.attriName_zhuiji,
			LocalString.attriName_lianzhan,
			LocalString.attriName_hphuifu,
			LocalString.attriName_zhenqihuifu,
			LocalString.attriName_jingli,
			LocalString.attriName_maxjingli,
			LocalString.attriName_skillweili,
			LocalString.attriName_waigongweili,
			LocalString.attriName_neigongweili,
			LocalString.attriName_qinggong,
			LocalString.attriName_qinggongmax,
			LocalString.attriName_jiasu,
			LocalString.attriName_buyejing,
			LocalString.attriName_qinggonghuifu,
			LocalString.attriName_jinglihuifu,
			LocalString.attriName_bukuai_1,
			LocalString.attriName_bukuai_1
		};
		JingJieMiaoShu = new string[14]
		{
			LocalString.jingjieName_1,
			LocalString.jingjieName_2,
			LocalString.jingjieName_3,
			LocalString.jingjieName_4,
			LocalString.jingjieName_5,
			LocalString.jingjieName_6,
			LocalString.jingjieName_7,
			LocalString.jingjieName_8,
			LocalString.jingjieName_9,
			LocalString.jingjieName_10,
			LocalString.jingjieName_11,
			LocalString.jingjieName_12,
			LocalString.jingjieName_13,
			LocalString.jingjieName_14
		};
		TIAN_GAN = new List<string>
		{
			LocalString.tiangan_1,
			LocalString.tiangan_2,
			LocalString.tiangan_3,
			LocalString.tiangan_4,
			LocalString.tiangan_5,
			LocalString.tiangan_6,
			LocalString.tiangan_7,
			LocalString.tiangan_8,
			LocalString.tiangan_9,
			LocalString.tiangan_10
		};
		m_StarStr = new string[7]
		{
			LocalString.tiangan_7,
			LocalString.tiangan_6,
			LocalString.tiangan_5,
			LocalString.tiangan_4,
			LocalString.tiangan_3,
			LocalString.tiangan_2,
			LocalString.tiangan_1
		};
		DI_ZHI = new List<string>
		{
			LocalString.dizhi_1,
			LocalString.dizhi_2,
			LocalString.dizhi_3,
			LocalString.dizhi_4,
			LocalString.dizhi_5,
			LocalString.dizhi_6,
			LocalString.dizhi_7,
			LocalString.dizhi_8,
			LocalString.dizhi_9,
			LocalString.dizhi_10,
			LocalString.dizhi_11,
			LocalString.dizhi_12
		};
		LUNAR = new string[12]
		{
			LocalString.lunar_1,
			LocalString.lunar_2,
			LocalString.lunar_3,
			LocalString.lunar_4,
			LocalString.lunar_5,
			LocalString.lunar_6,
			LocalString.lunar_7,
			LocalString.lunar_8,
			LocalString.lunar_9,
			LocalString.lunar_10,
			LocalString.lunar_11,
			LocalString.lunar_12
		};
		LUNARDAY = new string[30]
		{
			LocalString.lunarday_1,
			LocalString.lunarday_2,
			LocalString.lunarday_3,
			LocalString.lunarday_4,
			LocalString.lunarday_5,
			LocalString.lunarday_6,
			LocalString.lunarday_7,
			LocalString.lunarday_8,
			LocalString.lunarday_9,
			LocalString.lunarday_10,
			LocalString.lunarday_11,
			LocalString.lunarday_12,
			LocalString.lunarday_13,
			LocalString.lunarday_14,
			LocalString.lunarday_15,
			LocalString.lunarday_16,
			LocalString.lunarday_17,
			LocalString.lunarday_18,
			LocalString.lunarday_19,
			LocalString.lunarday_20,
			LocalString.lunarday_21,
			LocalString.lunarday_22,
			LocalString.lunarday_23,
			LocalString.lunarday_24,
			LocalString.lunarday_25,
			LocalString.lunarday_26,
			LocalString.lunarday_27,
			LocalString.lunarday_28,
			LocalString.lunarday_29,
			LocalString.lunarday_30
		};
		TERMS = new string[24]
		{
			LocalString.terms_1,
			LocalString.terms_2,
			LocalString.terms_3,
			LocalString.terms_4,
			LocalString.terms_5,
			LocalString.terms_6,
			LocalString.terms_7,
			LocalString.terms_8,
			LocalString.terms_9,
			LocalString.terms_10,
			LocalString.terms_11,
			LocalString.terms_12,
			LocalString.terms_13,
			LocalString.terms_14,
			LocalString.terms_15,
			LocalString.terms_16,
			LocalString.terms_17,
			LocalString.terms_18,
			LocalString.terms_19,
			LocalString.terms_20,
			LocalString.terms_21,
			LocalString.terms_22,
			LocalString.terms_23,
			LocalString.terms_24
		};
		menpaiNameList = new string[6]
		{
			LocalString.unjoined,
			LocalString.waimen,
			LocalString.neimen,
			LocalString.guanmen,
			LocalString.qinchuan,
			LocalString.zhangmen
		};
		bagTypeName = new Dictionary<string, string>
		{
			{
				"0",
				LocalString.bagType_1
			},
			{
				"1",
				LocalString.bagType_2
			},
			{
				"2",
				LocalString.attriName_qixue
			},
			{
				"3",
				LocalString.attriName_zhenqi
			}
		};
		taoluDes = new Dictionary<TAOLU_TYPE, string>
		{
			{
				TAOLU_TYPE.TAOLU_JIAN,
				LocalString.sword
			},
			{
				TAOLU_TYPE.TAOLU_DAO,
				LocalString.knife
			},
			{
				TAOLU_TYPE.TAOLU_QIANG,
				LocalString.spear
			},
			{
				TAOLU_TYPE.TAOLU_QUAN,
				LocalString.fist
			},
			{
				TAOLU_TYPE.TAOLU_ANQI,
				LocalString.attriName_anqi
			}
		};
		FabricationDes = new string[10]
		{
			LocalString.attriName_liandao,
			LocalString.attriName_lianqi,
			LocalString.attriName_qiaoshou,
			LocalString.attriName_fengren,
			LocalString.attriName_niangjiu,
			LocalString.attriName_cook,
			LocalString.attriName_nongshi,
			LocalString.attriName_nongshi,
			LocalString.livingType_9,
			LocalString.livingType_10
		};
		livingTypeDes = new Dictionary<string, string>
		{
			{
				"1",
				LocalString.attriName_liandao
			},
			{
				"2",
				LocalString.attriName_lianqi
			},
			{
				"3",
				LocalString.attriName_qiaoshou
			},
			{
				"4",
				LocalString.attriName_fengren
			},
			{
				"5",
				LocalString.attriName_niangjiu
			},
			{
				"6",
				LocalString.attriName_cook
			},
			{
				"7",
				LocalString.attriName_nongshi
			},
			{
				"8",
				LocalString.attriName_nongshi
			},
			{
				"9",
				LocalString.livingType_9
			},
			{
				"10",
				LocalString.livingType_10
			}
		};
		miscValue3Des = new Dictionary<string, string>
		{
			{
				"1",
				LocalString.miscValue_1
			},
			{
				"2",
				LocalString.miscValue_2
			},
			{
				"3",
				LocalString.miscValue_3
			},
			{
				"4",
				LocalString.miscValue_4
			},
			{
				"5",
				LocalString.miscValue_5
			},
			{
				"6",
				LocalString.miscValue_6
			},
			{
				"7",
				LocalString.miscValue_7
			},
			{
				"8",
				LocalString.miscValue_8
			},
			{
				"9",
				LocalString.miscValue_9
			},
			{
				"10",
				LocalString.miscValue_9
			},
			{
				"11",
				LocalString.miscValue_11
			}
		};
		GameMode = new string[4]
		{
			LocalString.gameMode_1,
			LocalString.gameMode_2,
			LocalString.gameMode_3,
			LocalString.gameMode_4
		};
		FilterTitleTypeOfNameDic = new Dictionary<int, List<string>>
		{
			{
				0,
				new List<string> { LocalString.allthings }
			},
			{
				1,
				new List<string>
				{
					LocalString.allthings,
					LocalString.sword,
					LocalString.knife,
					LocalString.attriName_qianggun,
					LocalString.attriName_boji
				}
			},
			{
				2,
				new List<string>
				{
					LocalString.allthings,
					LocalString.hujia,
					LocalString.xiezi,
					LocalString.yaodaihushou
				}
			},
			{
				3,
				new List<string>
				{
					LocalString.allthings,
					LocalString.jiezi,
					LocalString.xianglian,
					LocalString.peishidiaozui,
					LocalString.baowu
				}
			},
			{
				4,
				new List<string>
				{
					LocalString.allthings,
					LocalString.title_danyao,
					LocalString.title_shiwu,
					LocalString.title_jiu
				}
			},
			{
				5,
				new List<string>
				{
					LocalString.allthings,
					LocalString.title_caijiwu,
					LocalString.quality_2,
					LocalString.jingmaiwuxuecailiao,
					LocalString.title_tesu
				}
			},
			{
				6,
				new List<string>
				{
					LocalString.allthings,
					LocalString.title_peifang
				}
			},
			{
				7,
				new List<string>
				{
					LocalString.allthings,
					LocalString.wuxuemiji,
					LocalString.mishumifa,
					LocalString.title_zaoyishu,
					LocalString.title_huajingjuan
				}
			},
			{
				8,
				new List<string>
				{
					LocalString.allthings,
					LocalString.title_liwu
				}
			},
			{
				9,
				new List<string>
				{
					LocalString.allthings,
					LocalString.title_renwu,
					LocalString.title_chushi,
					LocalString.title_shenghuo,
					LocalString.zuoqi,
					LocalString.texiao,
					LocalString.shizhuang
				}
			}
		};
		BALDRIC_DES = new string[5]
		{
			LocalString.jiezi,
			LocalString.xianglian,
			LocalString.diaozui,
			LocalString.baowu,
			LocalString.title_all
		};
		ARMOR_DES = new string[4]
		{
			LocalString.hujia,
			LocalString.yaodai,
			LocalString.xiezi,
			LocalString.title_all
		};
		WEAPON_DES = new string[7]
		{
			LocalString.sword,
			LocalString.knife,
			LocalString.attriName_qianggun,
			LocalString.attriName_boji,
			LocalString.attriName_anqi,
			LocalString.swing,
			LocalString.title_all
		};
		playerNames_DangMo = new string[1] { LocalString.playerNames_DangMo_1 };
		playerNames = new string[5]
		{
			LocalString.playerNames_1,
			LocalString.playerNames_2,
			LocalString.playerNames_3,
			LocalString.playerNames_4,
			LocalString.playerNames_5
		};
		INTERACT_STR = new string[8]
		{
			LocalString.talk,
			LocalString.interact_2,
			LocalString.shop,
			LocalString.title_shenghuo,
			LocalString.qingjiao,
			LocalString.weituo2,
			LocalString.tour,
			LocalString.title_tesu
		};
		m_FirstName = new List<string>
		{
			LocalString.firstname_1,
			LocalString.firstname_2,
			LocalString.firstname_3,
			LocalString.firstname_4,
			LocalString.firstname_5,
			LocalString.firstname_6,
			LocalString.firstname_7,
			LocalString.firstname_8,
			LocalString.firstname_9,
			LocalString.firstname_10,
			LocalString.firstname_11,
			LocalString.firstname_12,
			LocalString.firstname_13,
			LocalString.firstname_14,
			LocalString.firstname_15,
			LocalString.firstname_16,
			LocalString.firstname_17,
			LocalString.firstname_18,
			LocalString.firstname_19,
			LocalString.firstname_20,
			LocalString.firstname_21,
			LocalString.firstname_22,
			LocalString.firstname_23,
			LocalString.firstname_24,
			LocalString.firstname_25,
			LocalString.firstname_26,
			LocalString.firstname_27,
			LocalString.firstname_28,
			LocalString.firstname_29,
			LocalString.firstname_30,
			LocalString.firstname_31,
			LocalString.firstname_32,
			LocalString.firstname_33,
			LocalString.firstname_34,
			LocalString.firstname_35,
			LocalString.firstname_36,
			LocalString.firstname_37,
			LocalString.firstname_38,
			LocalString.firstname_39
		};
		MartialDes = new string[10]
		{
			LocalString.martial_1,
			LocalString.martial_2,
			LocalString.martial_3,
			LocalString.martial_4,
			LocalString.martial_5,
			LocalString.martial_6,
			LocalString.martial_7,
			LocalString.itemRarity_8,
			LocalString.itemRarity_9,
			LocalString.itemRarity_10
		};
		RarityDes = new string[10]
		{
			LocalString.itemRarity_1,
			LocalString.itemRarity_2,
			LocalString.itemRarity_3,
			LocalString.itemRarity_4,
			LocalString.itemRarity_5,
			LocalString.itemRarity_6,
			LocalString.itemRarity_7,
			LocalString.itemRarity_8,
			LocalString.itemRarity_9,
			LocalString.itemRarity_10
		};
		LevelDes = new string[7]
		{
			LocalString.itemLevel_1,
			LocalString.itemLevel_2,
			LocalString.itemLevel_3,
			LocalString.itemLevel_4,
			LocalString.itemLevel_5,
			LocalString.itemLevel_6,
			LocalString.itemLevel_7
		};
		QualityDes = new string[5]
		{
			LocalString.quality_1,
			LocalString.quality_2,
			LocalString.quality_3,
			LocalString.quality_4,
			LocalString.quality_5
		};
		achieveTitle = new string[4]
		{
			LocalString.plot,
			LocalString.identity2,
			LocalString.tansuo,
			LocalString.Menpai
		};
		faceTitleDes = new string[12]
		{
			LocalString.faceTitle_1,
			LocalString.faceTitle_2,
			LocalString.faceTitle_3,
			LocalString.faceTitle_4,
			LocalString.faceTitle_5,
			LocalString.faceTitle_6,
			LocalString.faceTitle_7,
			LocalString.faceTitle_8,
			LocalString.faceTitle_9,
			LocalString.faceTitle_10,
			LocalString.faceTitle_11,
			LocalString.faceTitle_12
		};
		faceSubTitleDes = new List<string>
		{
			LocalString.faceSubTitle_1,
			LocalString.faceSubTitle_2,
			LocalString.faceSubTitle_3,
			LocalString.faceSubTitle_4,
			LocalString.faceSubTitle_5,
			LocalString.faceSubTitle_6,
			LocalString.faceSubTitle_7,
			LocalString.faceSubTitle_8,
			LocalString.faceSubTitle_9,
			LocalString.faceSubTitle_10,
			LocalString.faceSubTitle_11,
			LocalString.faceSubTitle_12,
			LocalString.faceSubTitle_13,
			LocalString.faceSubTitle_14,
			LocalString.faceSubTitle_15,
			LocalString.faceSubTitle_16,
			LocalString.faceSubTitle_17,
			LocalString.faceSubTitle_18,
			LocalString.faceSubTitle_19,
			LocalString.faceSubTitle_20,
			LocalString.faceSubTitle_21,
			LocalString.faceSubTitle_22,
			LocalString.faceSubTitle_23,
			LocalString.faceSubTitle_24,
			LocalString.faceSubTitle_25,
			LocalString.faceSubTitle_26,
			LocalString.faceSubTitle_27,
			LocalString.faceSubTitle_28,
			LocalString.faceSubTitle_29,
			LocalString.faceSubTitle_30,
			LocalString.faceSubTitle_31,
			LocalString.faceSubTitle_32,
			LocalString.faceSubTitle_33,
			LocalString.faceSubTitle_34,
			LocalString.faceSubTitle_35,
			LocalString.faceSubTitle_36,
			LocalString.faceSubTitle_37,
			LocalString.faceSubTitle_38,
			LocalString.faceSubTitle_39,
			LocalString.faceSubTitle_40,
			LocalString.faceSubTitle_41,
			LocalString.faceSubTitle_42,
			LocalString.faceSubTitle_43,
			LocalString.faceSubTitle_44,
			LocalString.faceSubTitle_45,
			LocalString.faceSubTitle_46,
			LocalString.faceSubTitle_47,
			LocalString.faceSubTitle_48,
			LocalString.faceSubTitle_49,
			LocalString.faceSubTitle_50,
			LocalString.faceSubTitle_51,
			LocalString.faceSubTitle_52,
			LocalString.faceSubTitle_53,
			LocalString.faceSubTitle_54,
			LocalString.faceSubTitle_55,
			LocalString.faceSubTitle_56,
			LocalString.faceSubTitle_57,
			LocalString.faceSubTitle_58,
			LocalString.faceSubTitle_59,
			LocalString.faceSubTitle_60,
			LocalString.faceSubTitle_61,
			LocalString.faceSubTitle_62,
			LocalString.faceSubTitle_63,
			LocalString.faceSubTitle_64,
			LocalString.faceSubTitle_65,
			LocalString.faceSubTitle_66,
			LocalString.faceSubTitle_67,
			LocalString.faceSubTitle_68,
			LocalString.faceSubTitle_69,
			LocalString.faceSubTitle_70,
			LocalString.faceSubTitle_71,
			LocalString.faceSubTitle_72,
			LocalString.faceSubTitle_73,
			LocalString.faceSubTitle_74,
			LocalString.faceSubTitle_75,
			LocalString.faceSubTitle_76,
			LocalString.faceSubTitle_77,
			LocalString.faceSubTitle_78,
			LocalString.faceSubTitle_79,
			LocalString.faceSubTitle_80,
			LocalString.faceSubTitle_81,
			LocalString.faceSubTitle_82,
			LocalString.faceSubTitle_83,
			LocalString.faceSubTitle_84,
			LocalString.faceSubTitle_85,
			LocalString.faceSubTitle_86,
			LocalString.faceSubTitle_87,
			LocalString.faceSubTitle_88,
			LocalString.faceSubTitle_89,
			LocalString.faceSubTitle_90,
			LocalString.faceSubTitle_91,
			LocalString.faceSubTitle_92,
			LocalString.faceSubTitle_93,
			LocalString.faceSubTitle_94,
			LocalString.faceSubTitle_95,
			LocalString.faceSubTitle_96,
			LocalString.faceSubTitle_97,
			LocalString.faceSubTitle_98,
			LocalString.faceSubTitle_99,
			LocalString.faceSubTitle_100,
			LocalString.faceSubTitle_101,
			LocalString.faceSubTitle_102,
			LocalString.faceSubTitle_103,
			LocalString.faceSubTitle_104,
			LocalString.faceSubTitle_105,
			LocalString.faceSubTitle_106,
			LocalString.faceSubTitle_107,
			LocalString.faceSubTitle_108,
			LocalString.faceSubTitle_109,
			LocalString.faceSubTitle_110,
			LocalString.faceSubTitle_111,
			LocalString.faceSubTitle_112,
			LocalString.faceSubTitle_113,
			LocalString.faceSubTitle_114,
			LocalString.faceSubTitle_115,
			LocalString.faceSubTitle_116,
			LocalString.faceSubTitle_117,
			LocalString.faceSubTitle_118,
			LocalString.faceSubTitle_119,
			LocalString.faceSubTitle_120,
			LocalString.faceSubTitle_121,
			LocalString.faceSubTitle_122,
			LocalString.faceSubTitle_123,
			LocalString.faceSubTitle_124,
			LocalString.faceSubTitle_125,
			LocalString.faceSubTitle_126,
			LocalString.faceSubTitle_127,
			LocalString.faceSubTitle_128,
			LocalString.faceSubTitle_129,
			LocalString.faceSubTitle_130,
			LocalString.faceSubTitle_131,
			LocalString.faceSubTitle_132,
			LocalString.faceSubTitle_133,
			LocalString.faceSubTitle_134,
			LocalString.faceSubTitle_135,
			LocalString.faceSubTitle_136,
			LocalString.faceSubTitle_137,
			LocalString.faceSubTitle_138,
			LocalString.faceSubTitle_139,
			LocalString.faceSubTitle_140,
			LocalString.faceSubTitle_141,
			LocalString.faceSubTitle_142,
			LocalString.faceSubTitle_143,
			LocalString.faceSubTitle_144,
			LocalString.faceSubTitle_145,
			LocalString.faceSubTitle_146,
			LocalString.faceSubTitle_147,
			LocalString.faceSubTitle_148,
			LocalString.faceSubTitle_149,
			LocalString.faceSubTitle_150,
			LocalString.faceSubTitle_151,
			LocalString.faceSubTitle_152,
			LocalString.faceSubTitle_153,
			LocalString.faceSubTitle_154,
			LocalString.faceSubTitle_155,
			LocalString.faceSubTitle_156,
			LocalString.faceSubTitle_157,
			LocalString.faceSubTitle_158,
			LocalString.faceSubTitle_159,
			LocalString.faceSubTitle_160,
			LocalString.faceSubTitle_161,
			LocalString.faceSubTitle_162,
			LocalString.faceSubTitle_163,
			LocalString.faceSubTitle_164,
			LocalString.faceSubTitle_165,
			LocalString.faceSubTitle_166,
			LocalString.faceSubTitle_167,
			LocalString.faceSubTitle_168,
			LocalString.faceSubTitle_169,
			LocalString.faceSubTitle_170,
			LocalString.faceSubTitle_171,
			LocalString.faceSubTitle_172,
			LocalString.faceSubTitle_173,
			LocalString.faceSubTitle_174,
			LocalString.faceSubTitle_175,
			LocalString.faceSubTitle_176,
			LocalString.faceSubTitle_177,
			LocalString.faceSubTitle_178,
			LocalString.faceSubTitle_179,
			LocalString.faceSubTitle_180,
			LocalString.faceSubTitle_181,
			LocalString.faceSubTitle_182,
			LocalString.faceSubTitle_183,
			LocalString.faceSubTitle_184,
			LocalString.faceSubTitle_185,
			LocalString.faceSubTitle_186,
			LocalString.faceSubTitle_187,
			LocalString.faceSubTitle_188,
			LocalString.faceSubTitle_189,
			LocalString.faceSubTitle_190,
			LocalString.faceSubTitle_191,
			LocalString.faceSubTitle_192,
			LocalString.faceSubTitle_193,
			LocalString.faceSubTitle_194,
			LocalString.faceSubTitle_195,
			LocalString.faceSubTitle_196,
			LocalString.faceSubTitle_197,
			LocalString.faceSubTitle_198,
			LocalString.faceSubTitle_199,
			LocalString.faceSubTitle_200,
			LocalString.faceSubTitle_201,
			LocalString.faceSubTitle_202,
			LocalString.faceSubTitle_203,
			LocalString.faceSubTitle_204,
			LocalString.faceSubTitle_205,
			LocalString.faceSubTitle_206,
			LocalString.faceSubTitle_207,
			LocalString.faceSubTitle_208,
			LocalString.faceSubTitle_209,
			LocalString.faceSubTitle_210,
			LocalString.faceSubTitle_211,
			LocalString.faceSubTitle_212,
			LocalString.faceSubTitle_213,
			LocalString.faceSubTitle_214,
			LocalString.faceSubTitle_215,
			LocalString.faceSubTitle_216,
			LocalString.faceSubTitle_217,
			LocalString.faceSubTitle_218,
			LocalString.faceSubTitle_219,
			LocalString.faceSubTitle_220,
			LocalString.faceSubTitle_221,
			LocalString.faceSubTitle_222,
			LocalString.faceSubTitle_223,
			LocalString.faceSubTitle_224,
			LocalString.faceSubTitle_225,
			LocalString.faceSubTitle_226,
			LocalString.faceSubTitle_227,
			LocalString.faceSubTitle_228,
			LocalString.faceSubTitle_229,
			LocalString.faceSubTitle_230,
			LocalString.faceSubTitle_231,
			LocalString.faceSubTitle_232,
			LocalString.faceSubTitle_233,
			LocalString.faceSubTitle_234,
			LocalString.faceSubTitle_235,
			LocalString.faceSubTitle_236,
			LocalString.faceSubTitle_237,
			LocalString.faceSubTitle_238,
			LocalString.faceSubTitle_239,
			LocalString.faceSubTitle_240,
			LocalString.faceSubTitle_241,
			LocalString.faceSubTitle_242,
			LocalString.faceSubTitle_243,
			LocalString.faceSubTitle_244,
			LocalString.faceSubTitle_245,
			LocalString.faceSubTitle_246,
			LocalString.faceSubTitle_247,
			LocalString.faceSubTitle_248,
			LocalString.faceSubTitle_249,
			LocalString.faceSubTitle_250,
			LocalString.faceSubTitle_251,
			LocalString.faceSubTitle_252,
			LocalString.faceSubTitle_253,
			LocalString.faceSubTitle_254,
			LocalString.faceSubTitle_255,
			LocalString.faceSubTitle_256,
			LocalString.faceSubTitle_257,
			LocalString.faceSubTitle_258,
			LocalString.faceSubTitle_259,
			LocalString.faceSubTitle_260,
			LocalString.faceSubTitle_261,
			LocalString.faceSubTitle_262,
			LocalString.faceSubTitle_263,
			LocalString.faceSubTitle_264,
			LocalString.faceSubTitle_265,
			LocalString.faceSubTitle_266,
			LocalString.faceSubTitle_267,
			LocalString.faceSubTitle_268,
			LocalString.faceSubTitle_269,
			LocalString.faceSubTitle_270,
			LocalString.faceSubTitle_271,
			LocalString.faceSubTitle_272,
			LocalString.faceSubTitle_273,
			LocalString.faceSubTitle_274,
			LocalString.faceSubTitle_275,
			LocalString.faceSubTitle_276,
			LocalString.faceSubTitle_277,
			LocalString.faceSubTitle_278,
			LocalString.faceSubTitle_279,
			LocalString.faceSubTitle_280,
			LocalString.faceSubTitle_281,
			LocalString.faceSubTitle_282,
			LocalString.faceSubTitle_283,
			LocalString.faceSubTitle_284,
			LocalString.faceSubTitle_285,
			LocalString.faceSubTitle_286,
			LocalString.faceSubTitle_287,
			LocalString.faceSubTitle_288,
			LocalString.faceSubTitle_289,
			LocalString.faceSubTitle_290,
			LocalString.faceSubTitle_291,
			LocalString.faceSubTitle_292,
			LocalString.faceSubTitle_293,
			LocalString.faceSubTitle_294,
			LocalString.faceSubTitle_295,
			LocalString.faceSubTitle_296,
			LocalString.faceSubTitle_297,
			LocalString.faceSubTitle_298,
			LocalString.faceSubTitle_299,
			LocalString.faceSubTitle_300,
			LocalString.faceSubTitle_301,
			LocalString.faceSubTitle_302,
			LocalString.faceSubTitle_303,
			LocalString.faceSubTitle_304,
			LocalString.faceSubTitle_305,
			LocalString.faceSubTitle_306,
			LocalString.faceSubTitle_307,
			LocalString.faceSubTitle_308,
			LocalString.faceSubTitle_309,
			LocalString.faceSubTitle_310,
			LocalString.faceSubTitle_311,
			LocalString.faceSubTitle_312,
			LocalString.faceSubTitle_313,
			LocalString.faceSubTitle_314,
			LocalString.faceSubTitle_315
		};
		menpaiAttriTypes = new List<string>
		{
			LocalString.menpaiattritype_0,
			LocalString.menpaiattritype_1,
			LocalString.menpaiattritype_2,
			LocalString.menpaiattritype_3,
			LocalString.menpaiattritype_4,
			LocalString.menpaiattritype_5,
			LocalString.menpaiattritype_6,
			LocalString.menpaiattritype_7,
			LocalString.menpaiattritype_8,
			LocalString.menpaiattritype_9,
			LocalString.menpaiattritype_10,
			LocalString.menpaiattritype_11,
			LocalString.menpaiattritype_12,
			LocalString.menpaiattritype_13
		};
		menpaiWorkTypes = new List<string>
		{
			LocalString.menpaiworktype_0,
			LocalString.menpaiworktype_1,
			LocalString.menpaiworktype_2,
			LocalString.menpaiworktype_3,
			LocalString.menpaiworktype_4,
			LocalString.menpaiworktype_5,
			LocalString.menpaiworktype_6,
			LocalString.menpaiworktype_7,
			LocalString.menpaiworktype_8,
			LocalString.menpaiworktype_9,
			LocalString.menpaiworktype_10,
			LocalString.menpaiworktype_11,
			LocalString.menpaiworktype_12,
			LocalString.menpaiworktype_13,
			LocalString.menpaiworktype_14,
			LocalString.menpaiworktype_15,
			LocalString.menpaiworktype_16,
			LocalString.menpaiworktype_17
		};
		menpaiQuestGroupTypes = new List<string>
		{
			LocalString.menpaiquestgrouptype_0,
			LocalString.menpaiquestgrouptype_1,
			LocalString.menpaiquestgrouptype_2,
			LocalString.menpaiquestgrouptype_3,
			LocalString.menpaiquestgrouptype_4,
			LocalString.menpaiquestgrouptype_5,
			LocalString.menpaiquestgrouptype_6,
			LocalString.menpaiquestgrouptype_7,
			LocalString.menpaiquestgrouptype_8,
			LocalString.menpaiquestgrouptype_9
		};
		jailInteractTypes = new List<string>
		{
			LocalString.jailinteracttype_0,
			LocalString.jailinteracttype_1,
			LocalString.jailinteracttype_2,
			LocalString.jailinteracttype_3,
			LocalString.jailinteracttype_4,
			LocalString.jailinteracttype_5,
			LocalString.jailinteracttype_6,
			LocalString.jailinteracttype_7,
			LocalString.jailinteracttype_8,
			LocalString.jailinteracttype_9,
			LocalString.jailinteracttype_10,
			LocalString.jailinteracttype_11,
			LocalString.jailinteracttype_12
		};
		menpaiBuildTypes = new List<string>
		{
			LocalString.menpaibuildtype_0,
			LocalString.menpaibuildtype_1,
			LocalString.menpaibuildtype_2,
			LocalString.menpaibuildtype_3,
			LocalString.menpaibuildtype_4,
			LocalString.menpaibuildtype_5,
			LocalString.menpaibuildtype_6,
			LocalString.menpaibuildtype_7
		};
		Months = new List<string>
		{
			LocalString.month_1,
			LocalString.month_2,
			LocalString.month_3,
			LocalString.month_4,
			LocalString.month_5,
			LocalString.month_6,
			LocalString.month_7,
			LocalString.month_8,
			LocalString.month_9,
			LocalString.month_10,
			LocalString.month_11,
			LocalString.month_12
		};
		dazuoDays = new List<string>
		{
			LocalString.dazuo_H_1,
			LocalString.dazuo_H_2,
			LocalString.dazuo_H_3,
			LocalString.dazuo_H_4,
			LocalString.dazuo_H_5,
			LocalString.dazuo_H_6,
			LocalString.dazuo_H_7,
			LocalString.dazuo_H_8,
			LocalString.dazuo_H_9,
			LocalString.dazuo_H_10,
			LocalString.dazuo_H_11,
			LocalString.dazuo_H_12
		};
		dazuoMonths = new List<string>
		{
			LocalString.dazuo_M_1,
			LocalString.dazuo_M_2,
			LocalString.dazuo_M_3,
			LocalString.dazuo_M_4,
			LocalString.dazuo_M_5,
			LocalString.dazuo_M_6,
			LocalString.dazuo_M_7,
			LocalString.dazuo_M_8,
			LocalString.dazuo_M_9,
			LocalString.dazuo_M_10,
			LocalString.dazuo_M_11,
			LocalString.dazuo_M_12
		};
	}
}
