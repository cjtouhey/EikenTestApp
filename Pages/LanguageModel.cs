namespace Lesson4ULanguageApp;
public class LanguageModel
{
    public string English { get; set; }
    public string Japanese { get; set; }
}

public class VocabularyLists
{
    // Index mapping (for your injected index from another class):
    // 0 = Grade 5, 1 = Grade 4, 2 = Grade 3, 3 = Pre-2, 4 = Grade 2, 5 = Pre-1, 6 = Grade 1

    public List<LanguageModel> Eiken5VocabCards = new List<LanguageModel>
    {
        new LanguageModel { English = "get up", Japanese = "起きる" },
        new LanguageModel { English = "go to school", Japanese = "学校へ行く" },
        new LanguageModel { English = "eat", Japanese = "食べる" },
        new LanguageModel { English = "drink", Japanese = "飲む" },
        new LanguageModel { English = "watch", Japanese = "見る" },
        new LanguageModel { English = "listen", Japanese = "聞く" },
        new LanguageModel { English = "speak", Japanese = "話す" },
        new LanguageModel { English = "read", Japanese = "読む" },
        new LanguageModel { English = "write", Japanese = "書く" },
        new LanguageModel { English = "study", Japanese = "勉強する" },
        new LanguageModel { English = "play", Japanese = "遊ぶ / する" },
        new LanguageModel { English = "sleep", Japanese = "寝る" },
        new LanguageModel { English = "come", Japanese = "来る" },
        new LanguageModel { English = "buy", Japanese = "買う" },
        new LanguageModel { English = "open", Japanese = "開ける" },
        new LanguageModel { English = "close", Japanese = "閉める" },
        new LanguageModel { English = "run", Japanese = "走る" },
        new LanguageModel { English = "walk", Japanese = "歩く" },
        new LanguageModel { English = "swim", Japanese = "泳ぐ" },
        new LanguageModel { English = "like", Japanese = "好き" },
        new LanguageModel { English = "weather", Japanese = "天気" },
        new LanguageModel { English = "morning", Japanese = "朝" },
        new LanguageModel { English = "evening", Japanese = "夕方 / 晩" },
        new LanguageModel { English = "friend", Japanese = "友達" },
        new LanguageModel { English = "family", Japanese = "家族" },
        new LanguageModel { English = "teacher", Japanese = "先生" },
        new LanguageModel { English = "library", Japanese = "図書館" },
        new LanguageModel { English = "station", Japanese = "駅" },
        new LanguageModel { English = "expensive", Japanese = "高い" },
        new LanguageModel { English = "delicious", Japanese = "おいしい" }
    };

    public List<LanguageModel> Eiken4VocabCards = new List<LanguageModel>
    {
        new LanguageModel { English = "throw away", Japanese = "捨てる" },
        new LanguageModel { English = "look after", Japanese = "世話をする" },
        new LanguageModel { English = "borrow", Japanese = "借りる" },
        new LanguageModel { English = "lend", Japanese = "貸す" },
        new LanguageModel { English = "forget", Japanese = "忘れる" },
        new LanguageModel { English = "remember", Japanese = "覚えている / 思い出す" },
        new LanguageModel { English = "invite", Japanese = "招待する" },
        new LanguageModel { English = "visit", Japanese = "訪れる" },
        new LanguageModel { English = "arrive", Japanese = "着く" },
        new LanguageModel { English = "leave", Japanese = "出発する / 去る" },
        new LanguageModel { English = "decide", Japanese = "決める" },
        new LanguageModel { English = "prepare", Japanese = "準備する" },
        new LanguageModel { English = "practice", Japanese = "練習する" },
        new LanguageModel { English = "travel", Japanese = "旅行する" },
        new LanguageModel { English = "choose", Japanese = "選ぶ" },
        new LanguageModel { English = "carry", Japanese = "運ぶ" },
        new LanguageModel { English = "fix", Japanese = "直す" },
        new LanguageModel { English = "clean", Japanese = "掃除する" },
        new LanguageModel { English = "expensive / high", Japanese = "高い" },
        new LanguageModel { English = "difficult", Japanese = "難しい" },
        new LanguageModel { English = "famous", Japanese = "有名な" },
        new LanguageModel { English = "popular", Japanese = "人気のある" },
        new LanguageModel { English = "useful", Japanese = "役に立つ" },
        new LanguageModel { English = "busy", Japanese = "忙しい" },
        new LanguageModel { English = "quiet", Japanese = "静かな" },
        new LanguageModel { English = "safe", Japanese = "安全な" },
        new LanguageModel { English = "airport", Japanese = "空港" },
        new LanguageModel { English = "hospital", Japanese = "病院" },
        new LanguageModel { English = "museum", Japanese = "博物館" },
        new LanguageModel { English = "present", Japanese = "プレゼント" }
    };

    public List<LanguageModel> Eiken3VocabCards = new List<LanguageModel>
    {
        new LanguageModel { English = "delay", Japanese = "遅らせる / 遅れ" },
        new LanguageModel { English = "protect", Japanese = "守る" },
        new LanguageModel { English = "explain", Japanese = "説明する" },
        new LanguageModel { English = "improve", Japanese = "改善する / 上達する" },
        new LanguageModel { English = "discover", Japanese = "発見する" },
        new LanguageModel { English = "collect", Japanese = "集める" },
        new LanguageModel { English = "solve", Japanese = "解決する" },
        new LanguageModel { English = "share", Japanese = "共有する" },
        new LanguageModel { English = "support", Japanese = "支える / 応援する" },
        new LanguageModel { English = "receive", Japanese = "受け取る" },
        new LanguageModel { English = "reply", Japanese = "返事をする" },
        new LanguageModel { English = "check", Japanese = "確認する" },
        new LanguageModel { English = "promise", Japanese = "約束する" },
        new LanguageModel { English = "worry", Japanese = "心配する" },
        new LanguageModel { English = "celebrate", Japanese = "祝う" },
        new LanguageModel { English = "environment", Japanese = "環境" },
        new LanguageModel { English = "culture", Japanese = "文化" },
        new LanguageModel { English = "tradition", Japanese = "伝統" },
        new LanguageModel { English = "festival", Japanese = "祭り" },
        new LanguageModel { English = "experience", Japanese = "経験" },
        new LanguageModel { English = "advice", Japanese = "助言" },
        new LanguageModel { English = "reason", Japanese = "理由" },
        new LanguageModel { English = "result", Japanese = "結果" },
        new LanguageModel { English = "service", Japanese = "サービス" },
        new LanguageModel { English = "volunteer", Japanese = "ボランティア" },
        new LanguageModel { English = "necessary", Japanese = "必要な" },
        new LanguageModel { English = "different", Japanese = "異なる" },
        new LanguageModel { English = "special", Japanese = "特別な" },
        new LanguageModel { English = "healthy", Japanese = "健康的な" },
        new LanguageModel { English = "crowded", Japanese = "混雑した" }
    };

    public List<LanguageModel> EikenPre2VocabCards = new List<LanguageModel>
    {
        new LanguageModel { English = "expand", Japanese = "拡大する" },
        new LanguageModel { English = "reduce", Japanese = "減らす" },
        new LanguageModel { English = "prevent", Japanese = "防ぐ" },
        new LanguageModel { English = "require", Japanese = "必要とする" },
        new LanguageModel { English = "announce", Japanese = "発表する" },
        new LanguageModel { English = "attend", Japanese = "出席する" },
        new LanguageModel { English = "cancel", Japanese = "中止する" },
        new LanguageModel { English = "compare", Japanese = "比較する" },
        new LanguageModel { English = "deliver", Japanese = "配達する" },
        new LanguageModel { English = "encourage", Japanese = "励ます" },
        new LanguageModel { English = "investigate", Japanese = "調査する" },
        new LanguageModel { English = "mention", Japanese = "言及する" },
        new LanguageModel { English = "provide", Japanese = "提供する" },
        new LanguageModel { English = "replace", Japanese = "取り替える" },
        new LanguageModel { English = "suggest", Japanese = "提案する" },
        new LanguageModel { English = "deadline", Japanese = "締め切り" },
        new LanguageModel { English = "applicant", Japanese = "応募者" },
        new LanguageModel { English = "schedule", Japanese = "予定 / スケジュール" },
        new LanguageModel { English = "facility", Japanese = "施設" },
        new LanguageModel { English = "resource", Japanese = "資源" },
        new LanguageModel { English = "habit", Japanese = "習慣" },
        new LanguageModel { English = "opportunity", Japanese = "機会" },
        new LanguageModel { English = "solution", Japanese = "解決策" },
        new LanguageModel { English = "audience", Japanese = "観客" },
        new LanguageModel { English = "pollution", Japanese = "汚染" },
        new LanguageModel { English = "convenient", Japanese = "便利な" },
        new LanguageModel { English = "efficient", Japanese = "効率的な" },
        new LanguageModel { English = "available", Japanese = "利用可能な" },
        new LanguageModel { English = "serious", Japanese = "深刻な" },
        new LanguageModel { English = "common", Japanese = "一般的な" }
    };

    public List<LanguageModel> Eiken2VocabCards = new List<LanguageModel>
    {
        new LanguageModel { English = "emit", Japanese = "放出する" },
        new LanguageModel { English = "consume", Japanese = "消費する" },
        new LanguageModel { English = "maintain", Japanese = "維持する" },
        new LanguageModel { English = "adapt", Japanese = "適応する" },
        new LanguageModel { English = "establish", Japanese = "設立する" },
        new LanguageModel { English = "distribute", Japanese = "分配する" },
        new LanguageModel { English = "estimate", Japanese = "見積もる / 推定する" },
        new LanguageModel { English = "generate", Japanese = "生み出す" },
        new LanguageModel { English = "preserve", Japanese = "保存する" },
        new LanguageModel { English = "restrict", Japanese = "制限する" },
        new LanguageModel { English = "abandon", Japanese = "放棄する" },
        new LanguageModel { English = "accompany", Japanese = "伴う" },
        new LanguageModel { English = "compensate", Japanese = "補う / 賠償する" },
        new LanguageModel { English = "contribute", Japanese = "貢献する" },
        new LanguageModel { English = "decline", Japanese = "減少する / 断る" },
        new LanguageModel { English = "beneficial", Japanese = "有益な" },
        new LanguageModel { English = "feasible", Japanese = "実行可能な" },
        new LanguageModel { English = "fragile", Japanese = "壊れやすい" },
        new LanguageModel { English = "significant", Japanese = "重要な / かなりの" },
        new LanguageModel { English = "shortage", Japanese = "不足" },
        new LanguageModel { English = "demand", Japanese = "需要" },
        new LanguageModel { English = "policy", Japanese = "政策" },
        new LanguageModel { English = "revenue", Japanese = "歳入 / 収益" },
        new LanguageModel { English = "infrastructure", Japanese = "インフラ" },
        new LanguageModel { English = "sustainability", Japanese = "持続可能性" },
        new LanguageModel { English = "obstacle", Japanese = "障害" },
        new LanguageModel { English = "consensus", Japanese = "合意" },
        new LanguageModel { English = "criteria", Japanese = "基準" },
        new LanguageModel { English = "vaccine", Japanese = "ワクチン" },
        new LanguageModel { English = "budget", Japanese = "予算" }
    };

    public List<LanguageModel> EikenPre1VocabCards = new List<LanguageModel>
    {
        new LanguageModel { English = "impartial", Japanese = "公平な / 偏りのない" },
        new LanguageModel { English = "erode", Japanese = "侵食する / むしばむ" },
        new LanguageModel { English = "lucid", Japanese = "明快な" },
        new LanguageModel { English = "volatile", Japanese = "不安定な / 変わりやすい" },
        new LanguageModel { English = "redundant", Japanese = "余分な / 冗長な" },
        new LanguageModel { English = "arduous", Japanese = "骨の折れる" },
        new LanguageModel { English = "endorse", Japanese = "支持する / 承認する" },
        new LanguageModel { English = "enact", Japanese = "制定する" },
        new LanguageModel { English = "exacerbate", Japanese = "悪化させる" },
        new LanguageModel { English = "foster", Japanese = "育む / 促進する" },
        new LanguageModel { English = "hinder", Japanese = "妨げる" },
        new LanguageModel { English = "mitigate", Japanese = "軽減する" },
        new LanguageModel { English = "proliferate", Japanese = "急増する" },
        new LanguageModel { English = "scrutinize", Japanese = "精査する" },
        new LanguageModel { English = "undermine", Japanese = "弱体化させる" },
        new LanguageModel { English = "ambiguity", Japanese = "曖昧さ" },
        new LanguageModel { English = "incentive", Japanese = "動機 / 誘因" },
        new LanguageModel { English = "precursor", Japanese = "前兆 / 前駆" },
        new LanguageModel { English = "prevalence", Japanese = "普及 / 蔓延" },
        new LanguageModel { English = "retaliation", Japanese = "報復" },
        new LanguageModel { English = "skepticism", Japanese = "懐疑" },
        new LanguageModel { English = "stigma", Japanese = "汚名" },
        new LanguageModel { English = "subsidy", Japanese = "補助金" },
        new LanguageModel { English = "vulnerable", Japanese = "脆弱な" },
        new LanguageModel { English = "warrant", Japanese = "正当化する / 保証する" },
        new LanguageModel { English = "pragmatic", Japanese = "実用的な" },
        new LanguageModel { English = "resilient", Japanese = "回復力のある" },
        new LanguageModel { English = "ambitious", Japanese = "野心的な" },
        new LanguageModel { English = "arbitrary", Japanese = "恣意的な" },
        new LanguageModel { English = "coherent", Japanese = "首尾一貫した" }
    };

    public List<LanguageModel> Eiken1VocabCards = new List<LanguageModel>
    {
        new LanguageModel { English = "conciliatory", Japanese = "融和的な" },
        new LanguageModel { English = "abrogate", Japanese = "廃止する / 破棄する" },
        new LanguageModel { English = "bromidic", Japanese = "陳腐な" },
        new LanguageModel { English = "obfuscate", Japanese = "不明瞭にする" },
        new LanguageModel { English = "bellicose", Japanese = "好戦的な" },
        new LanguageModel { English = "pedantic", Japanese = "街学的な" },
        new LanguageModel { English = "capricious", Japanese = "気まぐれな" },
        new LanguageModel { English = "conflate", Japanese = "混同する / 融合する" },
        new LanguageModel { English = "ossify", Japanese = "硬直化する" },
        new LanguageModel { English = "prevaricate", Japanese = "言い逃れをする" },
        new LanguageModel { English = "salubrious", Japanese = "健康によい" },
        new LanguageModel { English = "parsimonious", Japanese = "けちな / 節約家の" },
        new LanguageModel { English = "inveterate", Japanese = "常習的な / 根深い" },
        new LanguageModel { English = "corroborate", Japanese = "裏付ける" },
        new LanguageModel { English = "vindicate", Japanese = "無実を証明する / 弁護する" },
        new LanguageModel { English = "expedite", Japanese = "迅速に進める" },
        new LanguageModel { English = "recalcitrant", Japanese = "反抗的な" },
        new LanguageModel { English = "sycophant", Japanese = "追従者" },
        new LanguageModel { English = "ephemeral", Japanese = "はかない / 短命な" },
        new LanguageModel { English = "quixotic", Japanese = "非現実的な" },
        new LanguageModel { English = "pusillanimous", Japanese = "臆病な" },
        new LanguageModel { English = "perspicacious", Japanese = "洞察力のある" },
        new LanguageModel { English = "lugubrious", Japanese = "悲しげな" },
        new LanguageModel { English = "obsequious", Japanese = "追従的な" },
        new LanguageModel { English = "tendentious", Japanese = "偏向した" },
        new LanguageModel { English = "equivocal", Japanese = "曖昧な / 両義的な" },
        new LanguageModel { English = "disparage", Japanese = "見下す / けなす" },
        new LanguageModel { English = "exonerate", Japanese = "免責する" },
        new LanguageModel { English = "hegemony", Japanese = "覇権" },
        new LanguageModel { English = "vicissitude", Japanese = "変遷 / 浮沈" }
    };

    public List<LanguageModel> GetListByGradeIndex(int gradeIndex)
    {
        return gradeIndex switch
        {
            0 => Eiken5VocabCards,
            1 => Eiken4VocabCards,
            2 => Eiken3VocabCards,
            3 => EikenPre2VocabCards,
            4 => Eiken2VocabCards,
            5 => EikenPre1VocabCards,
            6 => Eiken1VocabCards,
            _ => Eiken5VocabCards
        };
    }
}

