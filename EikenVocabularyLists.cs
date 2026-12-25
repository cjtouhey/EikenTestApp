namespace Lesson4ULanguageApp;
public class EikenCardModel
{
    public string English { get; set; }
    public string Japanese { get; set; }
    public string ExampleSentence { get; set; }
    public string BlankedSentence { get; set; }
    public string SentenceJapanese { get; set; }
}

public class EikenVocabularyLists
{
    // Index mapping for injected grade index:
    // 0 = Grade 5, 1 = Grade 4, 2 = Grade 3, 3 = Pre-2, 4 = Grade 2, 5 = Pre-1, 6 = Grade 1

    public List<EikenCardModel> Eiken5Cards = new List<EikenCardModel>
    {
        new EikenCardModel
        {
            English = "get up",
            Japanese = "起きる",
            ExampleSentence = "I get up at six every morning.",
            BlankedSentence = "I (     ) at six every morning.",
            SentenceJapanese = "私は毎朝6時に起きます。"
        },
        new EikenCardModel
        {
            English = "eat",
            Japanese = "食べる",
            ExampleSentence = "We eat breakfast together at 7:30.",
            BlankedSentence = "We (     ) breakfast together at 7:30.",
            SentenceJapanese = "私たちは7時半に一緒に朝ごはんを食べます。"
        },
        new EikenCardModel
        {
            English = "drink",
            Japanese = "飲む",
            ExampleSentence = "My father drinks coffee after dinner.",
            BlankedSentence = "My father (     ) coffee after dinner.",
            SentenceJapanese = "父は夕食のあとにコーヒーを飲みます。"
        },
        new EikenCardModel
        {
            English = "watch",
            Japanese = "見る",
            ExampleSentence = "Kenji watches soccer on TV on Sundays.",
            BlankedSentence = "Kenji (     ) soccer on TV on Sundays.",
            SentenceJapanese = "ケンジは日曜日にテレビでサッカーを見ます。"
        },
        new EikenCardModel
        {
            English = "listen",
            Japanese = "聞く",
            ExampleSentence = "Please listen to the teacher carefully.",
            BlankedSentence = "Please (     ) to the teacher carefully.",
            SentenceJapanese = "先生の話を注意深く聞いてください。"
        },
        new EikenCardModel
        {
            English = "speak",
            Japanese = "話す",
            ExampleSentence = "Can you speak English well?",
            BlankedSentence = "Can you (     ) English well?",
            SentenceJapanese = "あなたは英語を上手に話せますか。"
        },
        new EikenCardModel
        {
            English = "read",
            Japanese = "読む",
            ExampleSentence = "Yumi reads two books every week.",
            BlankedSentence = "Yumi (     ) two books every week.",
            SentenceJapanese = "ユミは毎週2冊の本を読みます。"
        },
        new EikenCardModel
        {
            English = "write",
            Japanese = "書く",
            ExampleSentence = "Please write your name on this paper.",
            BlankedSentence = "Please (     ) your name on this paper.",
            SentenceJapanese = "この紙にあなたの名前を書いてください。"
        },
        new EikenCardModel
        {
            English = "study",
            Japanese = "勉強する",
            ExampleSentence = "I study math in my room every evening.",
            BlankedSentence = "I (     ) math in my room every evening.",
            SentenceJapanese = "私は毎晩自分の部屋で数学を勉強します。"
        },
        new EikenCardModel
        {
            English = "play",
            Japanese = "遊ぶ / する",
            ExampleSentence = "The boys play baseball in the park after school.",
            BlankedSentence = "The boys (     ) baseball in the park after school.",
            SentenceJapanese = "少年たちは放課後に公園で野球をします。"
        },
        new EikenCardModel
        {
            English = "sleep",
            Japanese = "寝る",
            ExampleSentence = "My cat sleeps on the sofa all afternoon.",
            BlankedSentence = "My cat (     ) on the sofa all afternoon.",
            SentenceJapanese = "私の猫は午後じゅうソファの上で寝ます。"
        },
        new EikenCardModel
        {
            English = "come",
            Japanese = "来る",
            ExampleSentence = "Please come to my house this Saturday.",
            BlankedSentence = "Please (     ) to my house this Saturday.",
            SentenceJapanese = "今週の土曜日に私の家に来てください。"
        },
        new EikenCardModel
        {
            English = "buy",
            Japanese = "買う",
            ExampleSentence = "I want to buy a new notebook today.",
            BlankedSentence = "I want to (     ) a new notebook today.",
            SentenceJapanese = "私は今日、新しいノートを買いたいです。"
        },
        new EikenCardModel
        {
            English = "open",
            Japanese = "開ける",
            ExampleSentence = "It is hot in here. Please open the window.",
            BlankedSentence = "It is hot in here. Please (     ) the window.",
            SentenceJapanese = "ここは暑いです。窓を開けてください。"
        },
        new EikenCardModel
        {
            English = "close",
            Japanese = "閉める",
            ExampleSentence = "Please close the door when you leave.",
            BlankedSentence = "Please (     ) the door when you leave.",
            SentenceJapanese = "出るときはドアを閉めてください。"
        },
        new EikenCardModel
        {
            English = "run",
            Japanese = "走る",
            ExampleSentence = "Taro runs in the park every morning.",
            BlankedSentence = "Taro (     ) in the park every morning.",
            SentenceJapanese = "タロウは毎朝公園を走ります。"
        },
        new EikenCardModel
        {
            English = "walk",
            Japanese = "歩く",
            ExampleSentence = "I usually walk to school with my friend.",
            BlankedSentence = "I usually (     ) to school with my friend.",
            SentenceJapanese = "私はたいてい友達と歩いて学校へ行きます。"
        },
        new EikenCardModel
        {
            English = "swim",
            Japanese = "泳ぐ",
            ExampleSentence = "She can swim very fast in the pool.",
            BlankedSentence = "She can (     ) very fast in the pool.",
            SentenceJapanese = "彼女はプールでとても速く泳げます。"
        },
        new EikenCardModel
        {
            English = "like",
            Japanese = "好き",
            ExampleSentence = "I like apples and bananas.",
            BlankedSentence = "I (     ) apples and bananas.",
            SentenceJapanese = "私はりんごとバナナが好きです。"
        },
        new EikenCardModel
        {
            English = "weather",
            Japanese = "天気",
            ExampleSentence = "The weather is very fine today.",
            BlankedSentence = "The (     ) is very fine today.",
            SentenceJapanese = "今日はとても良い天気です。"
        },
        new EikenCardModel
        {
            English = "morning",
            Japanese = "朝",
            ExampleSentence = "Good morning! How are you today?",
            BlankedSentence = "Good (     )! How are you today?",
            SentenceJapanese = "おはようございます！今日はお元気ですか。"
        },
        new EikenCardModel
        {
            English = "evening",
            Japanese = "夕方 / 晩",
            ExampleSentence = "We often watch movies in the evening.",
            BlankedSentence = "We often watch movies in the (     ).",
            SentenceJapanese = "私たちはよく晩に映画を見ます。"
        },
        new EikenCardModel
        {
            English = "friend",
            Japanese = "友達",
            ExampleSentence = "Aya is my best friend at school.",
            BlankedSentence = "Aya is my best (     ) at school.",
            SentenceJapanese = "アヤは学校で私の一番の親友です。"
        },
        new EikenCardModel
        {
            English = "family",
            Japanese = "家族",
            ExampleSentence = "There are four people in my family.",
            BlankedSentence = "There are four people in my (     ).",
            SentenceJapanese = "私の家族は4人です。"
        },
        new EikenCardModel
        {
            English = "teacher",
            Japanese = "先生",
            ExampleSentence = "Mr. Sato is our English teacher.",
            BlankedSentence = "Mr. Sato is our English (     ).",
            SentenceJapanese = "佐藤先生は私たちの英語の先生です。"
        },
        new EikenCardModel
        {
            English = "library",
            Japanese = "図書館",
            ExampleSentence = "Many students read books at the library.",
            BlankedSentence = "Many students read books at the (     ).",
            SentenceJapanese = "多くの生徒が図書館で本を読みます。"
        },
        new EikenCardModel
        {
            English = "station",
            Japanese = "駅",
            ExampleSentence = "My father goes to the station by bicycle.",
            BlankedSentence = "My father goes to the (     ) by bicycle.",
            SentenceJapanese = "父は自転車で駅へ行きます。"
        },
        new EikenCardModel
        {
            English = "delicious",
            Japanese = "おいしい",
            ExampleSentence = "This curry is very delicious.",
            BlankedSentence = "This curry is very (     ).",
            SentenceJapanese = "このカレーはとてもおいしいです。"
        },
        new EikenCardModel
        {
            English = "hungry",
            Japanese = "空腹の",
            ExampleSentence = "I am hungry. Let's have lunch now.",
            BlankedSentence = "I am (     ). Let's have lunch now.",
            SentenceJapanese = "お腹がすきました。今すぐ昼食を食べましょう。"
        },
        new EikenCardModel
        {
            English = "beautiful",
            Japanese = "美しい",
            ExampleSentence = "Look at those beautiful flowers in the garden.",
            BlankedSentence = "Look at those (     ) flowers in the garden.",
            SentenceJapanese = "庭にあるあの美しい花を見てください。"
        }
    };

    public List<EikenCardModel> Eiken4Cards = new List<EikenCardModel>
    {
        new EikenCardModel
        {
            English = "throw away",
            Japanese = "捨てる",
            ExampleSentence = "Please throw away the empty cans in that bin.",
            BlankedSentence = "Please (     ) the empty cans in that bin.",
            SentenceJapanese = "あのゴミ箱に空き缶を捨ててください。"
        },
        new EikenCardModel
        {
            English = "look after",
            Japanese = "世話をする",
            ExampleSentence = "Mika looks after her little brother on weekends.",
            BlankedSentence = "Mika (     ) her little brother on weekends.",
            SentenceJapanese = "ミカは週末に弟の世話をします。"
        },
        new EikenCardModel
        {
            English = "borrow",
            Japanese = "借りる",
            ExampleSentence = "May I borrow your dictionary for a minute?",
            BlankedSentence = "May I (     ) your dictionary for a minute?",
            SentenceJapanese = "少しの間、あなたの辞書を借りてもいいですか。"
        },
        new EikenCardModel
        {
            English = "lend",
            Japanese = "貸す",
            ExampleSentence = "Could you lend me your pen until tomorrow?",
            BlankedSentence = "Could you (     ) me your pen until tomorrow?",
            SentenceJapanese = "明日まであなたのペンを貸してもらえますか。"
        },
        new EikenCardModel
        {
            English = "forget",
            Japanese = "忘れる",
            ExampleSentence = "Don't forget to bring your homework tomorrow.",
            BlankedSentence = "Don't (     ) to bring your homework tomorrow.",
            SentenceJapanese = "明日宿題を持ってくるのを忘れないでください。"
        },
        new EikenCardModel
        {
            English = "remember",
            Japanese = "覚えている / 思い出す",
            ExampleSentence = "I remember meeting him at the station last year.",
            BlankedSentence = "I (     ) meeting him at the station last year.",
            SentenceJapanese = "昨年駅で彼に会ったのを覚えています。"
        },
        new EikenCardModel
        {
            English = "invite",
            Japanese = "招待する",
            ExampleSentence = "Tom invited all his classmates to his birthday party.",
            BlankedSentence = "Tom (     ) all his classmates to his birthday party.",
            SentenceJapanese = "トムはクラスメイト全員を誕生日パーティーに招待しました。"
        },
        new EikenCardModel
        {
            English = "visit",
            Japanese = "訪れる",
            ExampleSentence = "We visited Kyoto with our grandparents last autumn.",
            BlankedSentence = "We (     ) Kyoto with our grandparents last autumn.",
            SentenceJapanese = "私たちは昨年の秋、祖父母と一緒に京都を訪れました。"
        },
        new EikenCardModel
        {
            English = "arrive",
            Japanese = "着く",
            ExampleSentence = "Our train will arrive at Tokyo Station at noon.",
            BlankedSentence = "Our train will (     ) at Tokyo Station at noon.",
            SentenceJapanese = "私たちの電車は正午に東京駅に着きます。"
        },
        new EikenCardModel
        {
            English = "leave",
            Japanese = "出発する / 去る",
            ExampleSentence = "The bus leaves the hotel at eight o'clock.",
            BlankedSentence = "The bus (     ) the hotel at eight o'clock.",
            SentenceJapanese = "バスは8時にホテルを出発します。"
        },
        new EikenCardModel
        {
            English = "decide",
            Japanese = "決める",
            ExampleSentence = "We decided to go camping in the mountains next month.",
            BlankedSentence = "We (     ) to go camping in the mountains next month.",
            SentenceJapanese = "私たちは来月山へキャンプに行くことに決めました。"
        },
        new EikenCardModel
        {
            English = "prepare",
            Japanese = "準備する",
            ExampleSentence = "My mother is preparing dinner in the kitchen right now.",
            BlankedSentence = "My mother is (     ) dinner in the kitchen right now.",
            SentenceJapanese = "母は今台所で夕食の準備をしています。"
        },
        new EikenCardModel
        {
            English = "practice",
            Japanese = "練習する",
            ExampleSentence = "Kenta practices the piano for an hour every day.",
            BlankedSentence = "Kenta (     ) the piano for an hour every day.",
            SentenceJapanese = "ケンタは毎日1時間ピアノを練習します。"
        },
        new EikenCardModel
        {
            English = "travel",
            Japanese = "旅行する",
            ExampleSentence = "She wants to travel around Europe next summer.",
            BlankedSentence = "She wants to (     ) around Europe next summer.",
            SentenceJapanese = "彼女は来年の夏にヨーロッパ中を旅行したいと思っています。"
        },
        new EikenCardModel
        {
            English = "choose",
            Japanese = "選ぶ",
            ExampleSentence = "You can choose any book from this shelf.",
            BlankedSentence = "You can (     ) any book from this shelf.",
            SentenceJapanese = "この棚から好きな本をどれでも選べます。"
        },
        new EikenCardModel
        {
            English = "carry",
            Japanese = "運ぶ",
            ExampleSentence = "Let me carry that heavy bag for you.",
            BlankedSentence = "Let me (     ) that heavy bag for you.",
            SentenceJapanese = "その重いカバンをあなたのために運びましょう。"
        },
        new EikenCardModel
        {
            English = "fix",
            Japanese = "直す",
            ExampleSentence = "My grandfather fixed my broken bicycle yesterday.",
            BlankedSentence = "My grandfather (     ) my broken bicycle yesterday.",
            SentenceJapanese = "昨日、祖父が私の壊れた自転車を直してくれました。"
        },
        new EikenCardModel
        {
            English = "clean",
            Japanese = "掃除する",
            ExampleSentence = "We clean our classroom every afternoon.",
            BlankedSentence = "We (     ) our classroom every afternoon.",
            SentenceJapanese = "私たちは毎日午後に教室を掃除します。"
        },
        new EikenCardModel
        {
            English = "difficult",
            Japanese = "難しい",
            ExampleSentence = "This science question is too difficult for me.",
            BlankedSentence = "This science question is too (     ) for me.",
            SentenceJapanese = "この理科の問題は私には難しすぎます。"
        },
        new EikenCardModel
        {
            English = "famous",
            Japanese = "有名な",
            ExampleSentence = "Mount Fuji is famous all over the world.",
            BlankedSentence = "Mount Fuji is (     ) all over the world.",
            SentenceJapanese = "富士山は世界中で有名です。"
        },
        new EikenCardModel
        {
            English = "popular",
            Japanese = "人気のある",
            ExampleSentence = "Soccer is very popular among junior high school students.",
            BlankedSentence = "Soccer is very (     ) among junior high school students.",
            SentenceJapanese = "サッカーは中学生の間でとても人気があります。"
        },
        new EikenCardModel
        {
            English = "useful",
            Japanese = "役に立つ",
            ExampleSentence = "This map is very useful when you travel.",
            BlankedSentence = "This map is very (     ) when you travel.",
            SentenceJapanese = "この地図は旅行するときにとても役に立ちます。"
        },
        new EikenCardModel
        {
            English = "busy",
            Japanese = "忙しい",
            ExampleSentence = "My father is always busy on Monday mornings.",
            BlankedSentence = "My father is always (     ) on Monday mornings.",
            SentenceJapanese = "父は月曜日の朝はいつも忙しいです。"
        },
        new EikenCardModel
        {
            English = "quiet",
            Japanese = "静かな",
            ExampleSentence = "Please be quiet in the hospital hallway.",
            BlankedSentence = "Please be (     ) in the hospital hallway.",
            SentenceJapanese = "病院の廊下では静かにしてください。"
        },
        new EikenCardModel
        {
            English = "safe",
            Japanese = "安全な",
            ExampleSentence = "This town is very safe even at night.",
            BlankedSentence = "This town is very (     ) even at night.",
            SentenceJapanese = "この町は夜でもとても安全です。"
        },
        new EikenCardModel
        {
            English = "airport",
            Japanese = "空港",
            ExampleSentence = "We arrived at the airport two hours before our flight.",
            BlankedSentence = "We arrived at the (     ) two hours before our flight.",
            SentenceJapanese = "私たちはフライトの2時間前に空港に着きました。"
        },
        new EikenCardModel
        {
            English = "hospital",
            Japanese = "病院",
            ExampleSentence = "Dr. Tanaka works at a large hospital near the river.",
            BlankedSentence = "Dr. Tanaka works at a large (     ) near the river.",
            SentenceJapanese = "田中先生は川の近くの大きな病院で働いています。"
        },
        new EikenCardModel
        {
            English = "museum",
            Japanese = "博物館 / 美術館",
            ExampleSentence = "We saw many old paintings at the museum.",
            BlankedSentence = "We saw many old paintings at the (     ).",
            SentenceJapanese = "私たちは美術館でたくさんの古い絵を見ました。"
        },
        new EikenCardModel
        {
            English = "present",
            Japanese = "プレゼント",
            ExampleSentence = "Thank you for giving me such a nice present.",
            BlankedSentence = "Thank you for giving me such a nice (     ).",
            SentenceJapanese = "こんなに素敵なプレゼントをくれてありがとう。"
        },
        new EikenCardModel
        {
            English = "carefully",
            Japanese = "注意深く",
            ExampleSentence = "Please read the instructions carefully before starting.",
            BlankedSentence = "Please read the instructions (     ) before starting.",
            SentenceJapanese = "始める前に説明書を注意深く読んでください。"
        }
    };

    public List<EikenCardModel> Eiken3Cards = new List<EikenCardModel>
    {
        new EikenCardModel
        {
            English = "delayed",
            Japanese = "遅れた",
            ExampleSentence = "The flight was delayed because of thick fog.",
            BlankedSentence = "The flight was (     ) because of thick fog.",
            SentenceJapanese = "濃霧のため、その便は遅れました。"
        },
        new EikenCardModel
        {
            English = "protect",
            Japanese = "守る",
            ExampleSentence = "We should do more to protect wild animals.",
            BlankedSentence = "We should do more to (     ) wild animals.",
            SentenceJapanese = "私たちは野生動物を守るためにもっと行動すべきです。"
        },
        new EikenCardModel
        {
            English = "explain",
            Japanese = "説明する",
            ExampleSentence = "The teacher explained the rules of the game clearly.",
            BlankedSentence = "The teacher (     ) the rules of the game clearly.",
            SentenceJapanese = "先生はゲームのルールを分かりやすく説明しました。"
        },
        new EikenCardModel
        {
            English = "improve",
            Japanese = "上達する / 改善する",
            ExampleSentence = "Reading English stories every day will improve your vocabulary.",
            BlankedSentence = "Reading English stories every day will (     ) your vocabulary.",
            SentenceJapanese = "毎日英語の物語を読むと語彙力が上がります。"
        },
        new EikenCardModel
        {
            English = "discover",
            Japanese = "発見する",
            ExampleSentence = "Scientists discovered a new kind of insect in the forest.",
            BlankedSentence = "Scientists (     ) a new kind of insect in the forest.",
            SentenceJapanese = "科学者たちは森で新種の昆虫を発見しました。"
        },
        new EikenCardModel
        {
            English = "collect",
            Japanese = "集める",
            ExampleSentence = "My hobby is collecting stamps from different countries.",
            BlankedSentence = "My hobby is (     ) stamps from different countries.",
            SentenceJapanese = "私の趣味はいろいろな国の切手を集めることです。"
        },
        new EikenCardModel
        {
            English = "solve",
            Japanese = "解決する",
            ExampleSentence = "The team worked together to solve the problem.",
            BlankedSentence = "The team worked together to (     ) the problem.",
            SentenceJapanese = "チームは協力してその問題を解決しました。"
        },
        new EikenCardModel
        {
            English = "share",
            Japanese = "共有する",
            ExampleSentence = "Can we share this umbrella until the rain stops?",
            BlankedSentence = "Can we (     ) this umbrella until the rain stops?",
            SentenceJapanese = "雨がやむまでこの傘を一緒に使ってもいいですか。"
        },
        new EikenCardModel
        {
            English = "support",
            Japanese = "支える / 応援する",
            ExampleSentence = "Many fans came to the stadium to support the local team.",
            BlankedSentence = "Many fans came to the stadium to (     ) the local team.",
            SentenceJapanese = "多くのファンが地元チームを応援するためにスタジアムへ来ました。"
        },
        new EikenCardModel
        {
            English = "receive",
            Japanese = "受け取る",
            ExampleSentence = "I received a postcard from my friend in Canada yesterday.",
            BlankedSentence = "I (     ) a postcard from my friend in Canada yesterday.",
            SentenceJapanese = "昨日カナダの友達から絵葉書を受け取りました。"
        },
        new EikenCardModel
        {
            English = "reply",
            Japanese = "返事をする",
            ExampleSentence = "Please reply to this email by Friday afternoon.",
            BlankedSentence = "Please (     ) to this email by Friday afternoon.",
            SentenceJapanese = "金曜日の午後までにこのメールに返信してください。"
        },
        new EikenCardModel
        {
            English = "check",
            Japanese = "確認する",
            ExampleSentence = "Please check your answers before handing in the test.",
            BlankedSentence = "Please (     ) your answers before handing in the test.",
            SentenceJapanese = "テストを提出する前に答えを確認してください。"
        },
        new EikenCardModel
        {
            English = "promise",
            Japanese = "約束する",
            ExampleSentence = "He promised to help me with my science project.",
            BlankedSentence = "He (     ) to help me with my science project.",
            SentenceJapanese = "彼は私の理科の課題を手伝うと約束してくれました。"
        },
        new EikenCardModel
        {
            English = "worry",
            Japanese = "心配する",
            ExampleSentence = "Don't worry about the exam; you studied very hard.",
            BlankedSentence = "Don't (     ) about the exam; you studied very hard.",
            SentenceJapanese = "試験のことは心配しないで。あなたはとても一生懸命勉強しました。"
        },
        new EikenCardModel
        {
            English = "celebrate",
            Japanese = "祝う",
            ExampleSentence = "We held a dinner party to celebrate my sister's graduation.",
            BlankedSentence = "We held a dinner party to (     ) my sister's graduation.",
            SentenceJapanese = "姉の卒業を祝うために夕食会を開きました。"
        },
        new EikenCardModel
        {
            English = "environment",
            Japanese = "環境",
            ExampleSentence = "Recycling paper and plastic helps save the environment.",
            BlankedSentence = "Recycling paper and plastic helps save the (     ).",
            SentenceJapanese = "紙やプラスチックをリサイクルすることは環境を守るのに役立ちます。"
        },
        new EikenCardModel
        {
            English = "culture",
            Japanese = "文化",
            ExampleSentence = "I am interested in learning about Japanese traditional culture.",
            BlankedSentence = "I am interested in learning about Japanese traditional (     ).",
            SentenceJapanese = "私は日本の伝統文化について学ぶことに興味があります。"
        },
        new EikenCardModel
        {
            English = "tradition",
            Japanese = "伝統",
            ExampleSentence = "Wearing kimono on New Year's Day is an old tradition in Japan.",
            BlankedSentence = "Wearing kimono on New Year's Day is an old (     ) in Japan.",
            SentenceJapanese = "元日に着物を着るのは日本の古い伝統です。"
        },
        new EikenCardModel
        {
            English = "festival",
            Japanese = "祭り",
            ExampleSentence = "Thousands of visitors come to see the summer festival every year.",
            BlankedSentence = "Thousands of visitors come to see the summer (     ) every year.",
            SentenceJapanese = "毎年何千人もの観光客が夏祭りを見に訪れます。"
        },
        new EikenCardModel
        {
            English = "experience",
            Japanese = "経験",
            ExampleSentence = "Studying abroad was a wonderful experience for me.",
            BlankedSentence = "Studying abroad was a wonderful (     ) for me.",
            SentenceJapanese = "留学は私にとって素晴らしい経験でした。"
        },
        new EikenCardModel
        {
            English = "advice",
            Japanese = "助言",
            ExampleSentence = "Thank you for giving me such helpful advice.",
            BlankedSentence = "Thank you for giving me such helpful (     ).",
            SentenceJapanese = "こんなに役に立つアドバイスをくれてありがとうございます。"
        },
        new EikenCardModel
        {
            English = "reason",
            Japanese = "理由",
            ExampleSentence = "Could you tell me the reason why you were late?",
            BlankedSentence = "Could you tell me the (     ) why you were late?",
            SentenceJapanese = "遅刻した理由を教えてもらえますか。"
        },
        new EikenCardModel
        {
            English = "result",
            Japanese = "結果",
            ExampleSentence = "The students were happy with the result of the speech contest.",
            BlankedSentence = "The students were happy with the (     ) of the speech contest.",
            SentenceJapanese = "生徒たちはスピーチコンテストの結果に満足していました。"
        },
        new EikenCardModel
        {
            English = "volunteer",
            Japanese = "ボランティア",
            ExampleSentence = "She works as a volunteer at the local animal shelter.",
            BlankedSentence = "She works as a (     ) at the local animal shelter.",
            SentenceJapanese = "彼女は地元の動物保護施設でボランティアとして働いています。"
        },
        new EikenCardModel
        {
            English = "necessary",
            Japanese = "必要な",
            ExampleSentence = "A passport is necessary when you travel to another country.",
            BlankedSentence = "A passport is (     ) when you travel to another country.",
            SentenceJapanese = "外国へ旅行するときにはパスポートが必要です。"
        },
        new EikenCardModel
        {
            English = "different",
            Japanese = "異なる",
            ExampleSentence = "People in different countries have different customs.",
            BlankedSentence = "People in (     ) countries have different customs.",
            SentenceJapanese = "異なる国の人々には異なる習慣があります。"
        },
        new EikenCardModel
        {
            English = "special",
            Japanese = "特別な",
            ExampleSentence = "Today is a special day because it is my mother's birthday.",
            BlankedSentence = "Today is a (     ) day because it is my mother's birthday.",
            SentenceJapanese = "今日は母の誕生日なので特別な日です。"
        },
        new EikenCardModel
        {
            English = "healthy",
            Japanese = "健康的な",
            ExampleSentence = "Eating plenty of vegetables keeps your body healthy.",
            BlankedSentence = "Eating plenty of vegetables keeps your body (     ).",
            SentenceJapanese = "野菜をたくさん食べることは体を健康に保ちます。"
        },
        new EikenCardModel
        {
            English = "crowded",
            Japanese = "混雑した",
            ExampleSentence = "The morning train is always crowded with commuters.",
            BlankedSentence = "The morning train is always (     ) with commuters.",
            SentenceJapanese = "朝の電車はいつも通勤客で混雑しています。"
        },
        new EikenCardModel
        {
            English = "abroad",
            Japanese = "海外へ",
            ExampleSentence = "My older brother plans to study abroad next year.",
            BlankedSentence = "My older brother plans to study (     ) next year.",
            SentenceJapanese = "兄は来年海外へ留学する計画を立てています。"
        }
    };

    public List<EikenCardModel> EikenPre2Cards = new List<EikenCardModel>
    {
        new EikenCardModel
        {
            English = "expand",
            Japanese = "拡大する",
            ExampleSentence = "The city plans to expand its public library next year.",
            BlankedSentence = "The city plans to (     ) its public library next year.",
            SentenceJapanese = "市は来年、公立図書館を拡大する計画です。"
        },
        new EikenCardModel
        {
            English = "reduce",
            Japanese = "減らす",
            ExampleSentence = "Turning off unused lights can reduce electricity costs.",
            BlankedSentence = "Turning off unused lights can (     ) electricity costs.",
            SentenceJapanese = "使っていない電気を消すと電気代を減らせます。"
        },
        new EikenCardModel
        {
            English = "prevent",
            Japanese = "防ぐ",
            ExampleSentence = "Washing your hands regularly helps prevent illness.",
            BlankedSentence = "Washing your hands regularly helps (     ) illness.",
            SentenceJapanese = "こまめに手を洗うことは病気を防ぐのに役立ちます。"
        },
        new EikenCardModel
        {
            English = "require",
            Japanese = "必要とする",
            ExampleSentence = "This job requires strong communication skills.",
            BlankedSentence = "This job (     ) strong communication skills.",
            SentenceJapanese = "この仕事には高いコミュニケーション能力が必要です。"
        },
        new EikenCardModel
        {
            English = "announce",
            Japanese = "発表する",
            ExampleSentence = "The school will announce the contest winners tomorrow.",
            BlankedSentence = "The school will (     ) the contest winners tomorrow.",
            SentenceJapanese = "学校は明日、コンテストの受賞者を発表します。"
        },
        new EikenCardModel
        {
            English = "attend",
            Japanese = "出席する",
            ExampleSentence = "Over two hundred people attended the international conference.",
            BlankedSentence = "Over two hundred people (     ) the international conference.",
            SentenceJapanese = "200人以上の人々がその国際会議に出席しました。"
        },
        new EikenCardModel
        {
            English = "cancel",
            Japanese = "中止する",
            ExampleSentence = "The outdoor concert was canceled due to heavy rain.",
            BlankedSentence = "The outdoor concert was (     ) due to heavy rain.",
            SentenceJapanese = "大雨のため、屋外コンサートは中止されました。"
        },
        new EikenCardModel
        {
            English = "compare",
            Japanese = "比較する",
            ExampleSentence = "Before buying a laptop, you should compare prices online.",
            BlankedSentence = "Before buying a laptop, you should (     ) prices online.",
            SentenceJapanese = "ノートパソコンを買う前に、オンラインで価格を比較すべきです。"
        },
        new EikenCardModel
        {
            English = "deliver",
            Japanese = "配達する",
            ExampleSentence = "The bakery delivers fresh bread to local cafes every morning.",
            BlankedSentence = "The bakery (     ) fresh bread to local cafes every morning.",
            SentenceJapanese = "そのパン屋は毎朝地元のカフェに焼きたてのパンを配達しています。"
        },
        new EikenCardModel
        {
            English = "encourage",
            Japanese = "励ます / 促す",
            ExampleSentence = "My coach always encourages me to try my best.",
            BlankedSentence = "My coach always (     ) me to try my best.",
            SentenceJapanese = "コーチはいつも私に全力を尽くすよう励ましてくれます。"
        },
        new EikenCardModel
        {
            English = "investigate",
            Japanese = "調査する",
            ExampleSentence = "Police are investigating the cause of the accident.",
            BlankedSentence = "Police are (     ) the cause of the accident.",
            SentenceJapanese = "警察は事故の原因を調査しています。"
        },
        new EikenCardModel
        {
            English = "mention",
            Japanese = "言及する",
            ExampleSentence = "She did not mention her new job during our conversation.",
            BlankedSentence = "She did not (     ) her new job during our conversation.",
            SentenceJapanese = "彼女は会話の中で新しい仕事について言及しませんでした。"
        },
        new EikenCardModel
        {
            English = "provide",
            Japanese = "提供する",
            ExampleSentence = "The hotel provides free shuttle buses from the station.",
            BlankedSentence = "The hotel (     ) free shuttle buses from the station.",
            SentenceJapanese = "そのホテルは駅から無料のシャトルバスを提供しています。"
        },
        new EikenCardModel
        {
            English = "replace",
            Japanese = "取り替える",
            ExampleSentence = "We need to replace the old batteries in the smoke detector.",
            BlankedSentence = "We need to (     ) the old batteries in the smoke detector.",
            SentenceJapanese = "火災報知器の古い電池を取り替える必要があります。"
        },
        new EikenCardModel
        {
            English = "suggest",
            Japanese = "提案する",
            ExampleSentence = "I suggest taking the express train to save time.",
            BlankedSentence = "I (     ) taking the express train to save time.",
            SentenceJapanese = "時間を節約するために急行列車に乗ることを提案します。"
        },
        new EikenCardModel
        {
            English = "deadline",
            Japanese = "締め切り",
            ExampleSentence = "All applications must be sent before the Friday deadline.",
            BlankedSentence = "All applications must be sent before the Friday (     ).",
            SentenceJapanese = "すべての申込書は金曜日の締め切り前に送らなければなりません。"
        },
        new EikenCardModel
        {
            English = "applicant",
            Japanese = "応募者",
            ExampleSentence = "Each applicant must submit a resume and two references.",
            BlankedSentence = "Each (     ) must submit a resume and two references.",
            SentenceJapanese = "各応募者は履歴書と2通の推薦状を提出しなければなりません。"
        },
        new EikenCardModel
        {
            English = "facility",
            Japanese = "施設",
            ExampleSentence = "The new sports facility includes a swimming pool and a gym.",
            BlankedSentence = "The new sports (     ) includes a swimming pool and a gym.",
            SentenceJapanese = "新しいスポーツ施設にはプールとジムが含まれています。"
        },
        new EikenCardModel
        {
            English = "resource",
            Japanese = "資源",
            ExampleSentence = "Fresh water is a precious resource that we must conserve.",
            BlankedSentence = "Fresh water is a precious (     ) that we must conserve.",
            SentenceJapanese = "淡水は私たちが大切にしなければならない貴重な資源です。"
        },
        new EikenCardModel
        {
            English = "habit",
            Japanese = "習慣",
            ExampleSentence = "Reading before bed is a good habit that helps me relax.",
            BlankedSentence = "Reading before bed is a good (     ) that helps me relax.",
            SentenceJapanese = "寝る前に読書をするのはリラックスするのに役立つ良い習慣です。"
        },
        new EikenCardModel
        {
            English = "opportunity",
            Japanese = "機会",
            ExampleSentence = "This internship is a great opportunity to learn business skills.",
            BlankedSentence = "This internship is a great (     ) to learn business skills.",
            SentenceJapanese = "このインターンシップはビジネススキルを学ぶ絶好の機会です。"
        },
        new EikenCardModel
        {
            English = "solution",
            Japanese = "解決策",
            ExampleSentence = "Scientists are working hard to find a solution to plastic waste.",
            BlankedSentence = "Scientists are working hard to find a (     ) to plastic waste.",
            SentenceJapanese = "科学者たちはプラスチック廃棄物の解決策を見つけるために懸命に研究しています。"
        },
        new EikenCardModel
        {
            English = "audience",
            Japanese = "観客",
            ExampleSentence = "The audience clapped loudly at the end of the play.",
            BlankedSentence = "The (     ) clapped loudly at the end of the play.",
            SentenceJapanese = "劇の終わりに観客は大きな拍手を送りました。"
        },
        new EikenCardModel
        {
            English = "pollution",
            Japanese = "汚染",
            ExampleSentence = "Air pollution has become a serious issue in many big cities.",
            BlankedSentence = "Air (     ) has become a serious issue in many big cities.",
            SentenceJapanese = "大気汚染は多くの大都市で深刻な問題になっています。"
        },
        new EikenCardModel
        {
            English = "convenient",
            Japanese = "便利な",
            ExampleSentence = "Living near a subway station is very convenient for commuting.",
            BlankedSentence = "Living near a subway station is very (     ) for commuting.",
            SentenceJapanese = "地下鉄の駅の近くに住むことは通勤にとても便利です。"
        },
        new EikenCardModel
        {
            English = "efficient",
            Japanese = "効率的な",
            ExampleSentence = "Using keyboard shortcuts is a more efficient way to work.",
            BlankedSentence = "Using keyboard shortcuts is a more (     ) way to work.",
            SentenceJapanese = "キーボードショートカットを使うことは、より効率的な仕事の進め方です。"
        },
        new EikenCardModel
        {
            English = "available",
            Japanese = "利用可能な",
            ExampleSentence = "Free Wi-Fi is available throughout the hotel.",
            BlankedSentence = "Free Wi-Fi is (     ) throughout the hotel.",
            SentenceJapanese = "ホテル全体で無料Wi-Fiが利用可能です。"
        },
        new EikenCardModel
        {
            English = "serious",
            Japanese = "深刻な",
            ExampleSentence = "Lack of sleep can cause serious health problems.",
            BlankedSentence = "Lack of sleep can cause (     ) health problems.",
            SentenceJapanese = "睡眠不足は深刻な健康問題を引き起こすことがあります。"
        },
        new EikenCardModel
        {
            English = "common",
            Japanese = "一般的な",
            ExampleSentence = "Colds are very common during the winter months.",
            BlankedSentence = "Colds are very (     ) during the winter months.",
            SentenceJapanese = "風邪は冬の時期には非常に一般的です。"
        },
        new EikenCardModel
        {
            English = "postpone",
            Japanese = "延期する",
            ExampleSentence = "They decided to postpone the baseball game until Sunday.",
            BlankedSentence = "They decided to (     ) the baseball game until Sunday.",
            SentenceJapanese = "彼らは野球の試合を日曜日まで延期することに決めました。"
        }
    };

    public List<EikenCardModel> Eiken2Cards = new List<EikenCardModel>
    {
        new EikenCardModel
        {
            English = "emit",
            Japanese = "放出する",
            ExampleSentence = "Solar panels generate power without emitting greenhouse gases.",
            BlankedSentence = "Solar panels generate power without (     ) greenhouse gases.",
            SentenceJapanese = "太陽光パネルは温室効果ガスを放出せずに発電します。"
        },
        new EikenCardModel
        {
            English = "consume",
            Japanese = "消費する",
            ExampleSentence = "Modern refrigerators consume much less electricity than older models.",
            BlankedSentence = "Modern refrigerators (     ) much less electricity than older models.",
            SentenceJapanese = "最新の冷蔵庫は古い機種よりもはるかに少ない電力しか消費しません。"
        },
        new EikenCardModel
        {
            English = "maintain",
            Japanese = "維持する",
            ExampleSentence = "Regular exercise helps maintain good physical and mental health.",
            BlankedSentence = "Regular exercise helps (     ) good physical and mental health.",
            SentenceJapanese = "定期的な運動は心身の健康を維持するのに役立ちます。"
        },
        new EikenCardModel
        {
            English = "adapt",
            Japanese = "適応する",
            ExampleSentence = "Animals must adapt to changes in their habitat to survive.",
            BlankedSentence = "Animals must (     ) to changes in their habitat to survive.",
            SentenceJapanese = "動物は生き残るために生息地の変化に適応しなければなりません。"
        },
        new EikenCardModel
        {
            English = "establish",
            Japanese = "設立する",
            ExampleSentence = "The university established a new research center for renewable energy.",
            BlankedSentence = "The university (     ) a new research center for renewable energy.",
            SentenceJapanese = "その大学は再生可能エネルギーの新しい研究センターを設立しました。"
        },
        new EikenCardModel
        {
            English = "distribute",
            Japanese = "分配する",
            ExampleSentence = "Volunteers distributed food and blankets to the flood victims.",
            BlankedSentence = "Volunteers (     ) food and blankets to the flood victims.",
            SentenceJapanese = "ボランティアたちは洪水の被災者に食料と毛布を配布しました。"
        },
        new EikenCardModel
        {
            English = "estimate",
            Japanese = "見積もる / 推定する",
            ExampleSentence = "Experts estimate that the bridge will take three years to complete.",
            BlankedSentence = "Experts (     ) that the bridge will take three years to complete.",
            SentenceJapanese = "専門家たちは、その橋の完成には3年かかると推定しています。"
        },
        new EikenCardModel
        {
            English = "generate",
            Japanese = "生み出す",
            ExampleSentence = "Wind turbines can generate enough electricity for thousands of homes.",
            BlankedSentence = "Wind turbines can (     ) enough electricity for thousands of homes.",
            SentenceJapanese = "風力タービンは何千もの家庭に十分な電力を生み出すことができます。"
        },
        new EikenCardModel
        {
            English = "preserve",
            Japanese = "保存する",
            ExampleSentence = "Local residents are working to preserve the historic wooden buildings.",
            BlankedSentence = "Local residents are working to (     ) the historic wooden buildings.",
            SentenceJapanese = "地元住民たちは歴史的な木造建築物を保存するために取り組んでいます。"
        },
        new EikenCardModel
        {
            English = "restrict",
            Japanese = "制限する",
            ExampleSentence = "New regulations restrict the amount of plastic waste factories can produce.",
            BlankedSentence = "New regulations (     ) the amount of plastic waste factories can produce.",
            SentenceJapanese = "新しい規制により、工場が出せるプラスチック廃棄物の量が制限されています。"
        },
        new EikenCardModel
        {
            English = "abandon",
            Japanese = "放棄する",
            ExampleSentence = "Heavy snow forced the climbers to abandon their attempt to reach the peak.",
            BlankedSentence = "Heavy snow forced the climbers to (     ) their attempt to reach the peak.",
            SentenceJapanese = "大雪のため、登山家たちは山頂への挑戦を断念せざるを得ませんでした。"
        },
        new EikenCardModel
        {
            English = "accompany",
            Japanese = "伴う",
            ExampleSentence = "Strong winds often accompany severe thunderstorms.",
            BlankedSentence = "Strong winds often (     ) severe thunderstorms.",
            SentenceJapanese = "激しい雷雨にはしばしば強風が伴います。"
        },
        new EikenCardModel
        {
            English = "compensate",
            Japanese = "補う / 賠償する",
            ExampleSentence = "The airline compensated passengers for the canceled flight.",
            BlankedSentence = "The airline (     ) passengers for the canceled flight.",
            SentenceJapanese = "航空会社は欠航になった便について乗客に補償を行いました。"
        },
        new EikenCardModel
        {
            English = "contribute",
            Japanese = "貢献する",
            ExampleSentence = "Everyone can contribute to reducing waste by bringing reusable bags.",
            BlankedSentence = "Everyone can (     ) to reducing waste by bringing reusable bags.",
            SentenceJapanese = "マイバッグを持参することで、誰もがゴミの削減に貢献できます。"
        },
        new EikenCardModel
        {
            English = "decline",
            Japanese = "減少する / 断る",
            ExampleSentence = "Sales of printed newspapers have steadily declined in recent years.",
            BlankedSentence = "Sales of printed newspapers have steadily (     ) in recent years.",
            SentenceJapanese = "紙の新聞の販売部数は近年着実に減少しています。"
        },
        new EikenCardModel
        {
            English = "beneficial",
            Japanese = "有益な",
            ExampleSentence = "Learning a second language is beneficial for brain health.",
            BlankedSentence = "Learning a second language is (     ) for brain health.",
            SentenceJapanese = "第二言語を学ぶことは脳の健康に有益です。"
        },
        new EikenCardModel
        {
            English = "feasible",
            Japanese = "実行可能な",
            ExampleSentence = "Engineers are searching for a feasible solution to urban traffic.",
            BlankedSentence = "Engineers are searching for a (     ) solution to urban traffic.",
            SentenceJapanese = "技術者たちは都市交通に対する実行可能な解決策を模索しています。"
        },
        new EikenCardModel
        {
            English = "fragile",
            Japanese = "壊れやすい",
            ExampleSentence = "Please handle that glass vase carefully because it is very fragile.",
            BlankedSentence = "Please handle that glass vase carefully because it is very (     ).",
            SentenceJapanese = "そのガラスの花瓶はとても壊れやすいので注意して扱ってください。"
        },
        new EikenCardModel
        {
            English = "significant",
            Japanese = "重要な / かなりの",
            ExampleSentence = "The new medicine showed a significant improvement in patient recovery.",
            BlankedSentence = "The new medicine showed a (     ) improvement in patient recovery.",
            SentenceJapanese = "その新薬は患者の回復において顕著な改善を示しました。"
        },
        new EikenCardModel
        {
            English = "shortage",
            Japanese = "不足",
            ExampleSentence = "A severe shortage of nurses has affected rural hospitals.",
            BlankedSentence = "A severe (     ) of nurses has affected rural hospitals.",
            SentenceJapanese = "深刻な看護師不足が地方の病院に影響を与えています。"
        },
        new EikenCardModel
        {
            English = "demand",
            Japanese = "需要",
            ExampleSentence = "Demand for electric vehicles has grown rapidly worldwide.",
            BlankedSentence = "(     ) for electric vehicles has grown rapidly worldwide.",
            SentenceJapanese = "電気自動車の需要は世界中で急速に高まっています。"
        },
        new EikenCardModel
        {
            English = "policy",
            Japanese = "政策",
            ExampleSentence = "The company introduced a new policy allowing remote work twice a week.",
            BlankedSentence = "The company introduced a new (     ) allowing remote work twice a week.",
            SentenceJapanese = "その会社は週2回のリモートワークを認める新しい方針を導入しました。"
        },
        new EikenCardModel
        {
            English = "revenue",
            Japanese = "歳入 / 収益",
            ExampleSentence = "Tourism is a major source of revenue for the island nation.",
            BlankedSentence = "Tourism is a major source of (     ) for the island nation.",
            SentenceJapanese = "観光はその島国にとって主要な収益源です。"
        },
        new EikenCardModel
        {
            English = "infrastructure",
            Japanese = "インフラ",
            ExampleSentence = "The government plans to invest billions in updating aging infrastructure.",
            BlankedSentence = "The government plans to invest billions in updating aging (     ).",
            SentenceJapanese = "政府は老朽化したインフラの更新に数十億を投資する計画です。"
        },
        new EikenCardModel
        {
            English = "sustainability",
            Japanese = "持続可能性",
            ExampleSentence = "Many fashion brands are now focusing on environmental sustainability.",
            BlankedSentence = "Many fashion brands are now focusing on environmental (     ).",
            SentenceJapanese = "多くのファッションブランドが現在、環境の持続可能性に注力しています。"
        },
        new EikenCardModel
        {
            English = "obstacle",
            Japanese = "障害",
            ExampleSentence = "High startup costs remain the biggest obstacle for young entrepreneurs.",
            BlankedSentence = "High startup costs remain the biggest (     ) for young entrepreneurs.",
            SentenceJapanese = "高い初期費用は、若手起業家にとって依然として最大の障害です。"
        },
        new EikenCardModel
        {
            English = "consensus",
            Japanese = "合意",
            ExampleSentence = "After hours of debate, the board finally reached a consensus.",
            BlankedSentence = "After hours of debate, the board finally reached a (     ).",
            SentenceJapanese = "何時間もの議論の末、理事会はついに合意に達しました。"
        },
        new EikenCardModel
        {
            English = "criteria",
            Japanese = "基準",
            ExampleSentence = "Applicants are evaluated based on strict academic criteria.",
            BlankedSentence = "Applicants are evaluated based on strict academic (     ).",
            SentenceJapanese = "応募者は厳格な学業基準に基づいて評価されます。"
        },
        new EikenCardModel
        {
            English = "budget",
            Japanese = "予算",
            ExampleSentence = "We need to finish the renovation project within our annual budget.",
            BlankedSentence = "We need to finish the renovation project within our annual (     ).",
            SentenceJapanese = "年間予算内で改装プロジェクトを完了させる必要があります。"
        },
        new EikenCardModel
        {
            English = "inevitable",
            Japanese = "避けられない",
            ExampleSentence = "With rapid advances in AI, some changes in the job market are inevitable.",
            BlankedSentence = "With rapid advances in AI, some changes in the job market are (     ).",
            SentenceJapanese = "AIの急速な進歩により、労働市場におけるいくつかの変化は避けられません。"
        }
    };

    public List<EikenCardModel> EikenPre1Cards = new List<EikenCardModel>
    {
        new EikenCardModel
        {
            English = "impartial",
            Japanese = "公平な / 偏りのない",
            ExampleSentence = "The committee remained impartial despite fierce lobbying from both sides.",
            BlankedSentence = "The committee remained (     ) despite fierce lobbying from both sides.",
            SentenceJapanese = "双方からの激しいロビー活動にもかかわらず、委員会は公平な立場を保ちました。"
        },
        new EikenCardModel
        {
            English = "erode",
            Japanese = "侵食する / むしばむ",
            ExampleSentence = "Rising shipping costs have eroded profit margins across the industry.",
            BlankedSentence = "Rising shipping costs have (     ) profit margins across the industry.",
            SentenceJapanese = "輸送コストの上昇が業界全体の利益率をむしばんでいます。"
        },
        new EikenCardModel
        {
            English = "lucid",
            Japanese = "明快な",
            ExampleSentence = "Her explanation was so lucid that even beginners understood the theory.",
            BlankedSentence = "Her explanation was so (     ) that even beginners understood the theory.",
            SentenceJapanese = "彼女の説明は非常に明快だったため、初心者でさえその理論を理解しました。"
        },
        new EikenCardModel
        {
            English = "volatile",
            Japanese = "不安定な / 変わりやすい",
            ExampleSentence = "Investors remained cautious due to volatile energy prices.",
            BlankedSentence = "Investors remained cautious due to (     ) energy prices.",
            SentenceJapanese = "不安定なエネルギー価格のため、投資家たちは慎重な姿勢を保ちました。"
        },
        new EikenCardModel
        {
            English = "redundant",
            Japanese = "余分な / 冗長な",
            ExampleSentence = "The editor cut several redundant paragraphs to tighten the article.",
            BlankedSentence = "The editor cut several (     ) paragraphs to tighten the article.",
            SentenceJapanese = "編集者は記事を引き締めるために、いくつかの冗長な段落を削除しました。"
        },
        new EikenCardModel
        {
            English = "arduous",
            Japanese = "骨の折れる",
            ExampleSentence = "Crossing the mountain range in winter proved to be an arduous journey.",
            BlankedSentence = "Crossing the mountain range in winter proved to be an (     ) journey.",
            SentenceJapanese = "冬にその山脈を越えることは、非常に骨の折れる旅となりました。"
        },
        new EikenCardModel
        {
            English = "endorse",
            Japanese = "支持する / 承認する",
            ExampleSentence = "Several prominent scientists endorsed the new climate initiative.",
            BlankedSentence = "Several prominent scientists (     ) the new climate initiative.",
            SentenceJapanese = "数名の著名な科学者がその新しい気候イニシアチブを支持しました。"
        },
        new EikenCardModel
        {
            English = "enact",
            Japanese = "制定する",
            ExampleSentence = "Parliament voted to enact stricter data privacy laws.",
            BlankedSentence = "Parliament voted to (     ) stricter data privacy laws.",
            SentenceJapanese = "議会はより厳格なデータプライバシー法を制定することを可決しました。"
        },
        new EikenCardModel
        {
            English = "exacerbate",
            Japanese = "悪化させる",
            ExampleSentence = "Deforestation can exacerbate flooding during heavy monsoon rains.",
            BlankedSentence = "Deforestation can (     ) flooding during heavy monsoon rains.",
            SentenceJapanese = "森林伐採は激しいモンスーンの雨の際の洪水を悪化させることがあります。"
        },
        new EikenCardModel
        {
            English = "foster",
            Japanese = "育む / 促進する",
            ExampleSentence = "Open dialogue helps foster trust between management and employees.",
            BlankedSentence = "Open dialogue helps (     ) trust between management and employees.",
            SentenceJapanese = "率直な対話は、経営陣と従業員の間の信頼を育むのに役立ちます。"
        },
        new EikenCardModel
        {
            English = "hinder",
            Japanese = "妨げる",
            ExampleSentence = "Poor road conditions hindered rescue efforts after the earthquake.",
            BlankedSentence = "Poor road conditions (     ) rescue efforts after the earthquake.",
            SentenceJapanese = "悪化した道路状況が地震後の救助活動を妨げました。"
        },
        new EikenCardModel
        {
            English = "mitigate",
            Japanese = "軽減する",
            ExampleSentence = "Planting trees along coastlines helps mitigate storm damage.",
            BlankedSentence = "Planting trees along coastlines helps (     ) storm damage.",
            SentenceJapanese = "海岸線に沿って木を植えることは、暴風雨の被害を軽減するのに役立ちます。"
        },
        new EikenCardModel
        {
            English = "proliferate",
            Japanese = "急増する",
            ExampleSentence = "Smart home devices have proliferated over the past decade.",
            BlankedSentence = "Smart home devices have (     ) over the past decade.",
            SentenceJapanese = "スマートホーム機器はこの10年間で急増しました。"
        },
        new EikenCardModel
        {
            English = "scrutinize",
            Japanese = "精査する",
            ExampleSentence = "Auditors carefully scrutinized every transaction in the annual report.",
            BlankedSentence = "Auditors carefully (     ) every transaction in the annual report.",
            SentenceJapanese = "監査人たちは年次報告書のすべての取引を慎重に精査しました。"
        },
        new EikenCardModel
        {
            English = "undermine",
            Japanese = "弱体化させる / 損なう",
            ExampleSentence = "Constant rumors began to undermine public trust in the agency.",
            BlankedSentence = "Constant rumors began to (     ) public trust in the agency.",
            SentenceJapanese = "絶え間ない噂が、その機関に対する国民の信頼を損ない始めました。"
        },
        new EikenCardModel
        {
            English = "ambiguity",
            Japanese = "曖昧さ",
            ExampleSentence = "Legal contracts should be written clearly to avoid any ambiguity.",
            BlankedSentence = "Legal contracts should be written clearly to avoid any (     ).",
            SentenceJapanese = "法的な契約書は曖昧さを避けるために明確に書かれるべきです。"
        },
        new EikenCardModel
        {
            English = "incentive",
            Japanese = "動機 / 誘因",
            ExampleSentence = "Tax breaks give companies a strong incentive to adopt clean energy.",
            BlankedSentence = "Tax breaks give companies a strong (     ) to adopt clean energy.",
            SentenceJapanese = "減税措置は企業にクリーンエネルギーを導入する強い動機を与えます。"
        },
        new EikenCardModel
        {
            English = "precursor",
            Japanese = "前兆 / 前駆",
            ExampleSentence = "Early telegraph networks were a precursor to modern telecommunications.",
            BlankedSentence = "Early telegraph networks were a (     ) to modern telecommunications.",
            SentenceJapanese = "初期の電信網は現代の電気通信の先駆けでした。"
        },
        new EikenCardModel
        {
            English = "prevalence",
            Japanese = "普及 / 蔓延",
            ExampleSentence = "Researchers studied the prevalence of remote work across tech firms.",
            BlankedSentence = "Researchers studied the (     ) of remote work across tech firms.",
            SentenceJapanese = "研究者たちはIT企業におけるリモートワークの普及状況を調査しました。"
        },
        new EikenCardModel
        {
            English = "retaliation",
            Japanese = "報復",
            ExampleSentence = "Trade tariffs often trigger retaliation from affected partner nations.",
            BlankedSentence = "Trade tariffs often trigger (     ) from affected partner nations.",
            SentenceJapanese = "貿易関税はしばしば影響を受けた相手国からの報復を引き起こします。"
        },
        new EikenCardModel
        {
            English = "skepticism",
            Japanese = "懐疑",
            ExampleSentence = "The bold claim was met with widespread skepticism among economists.",
            BlankedSentence = "The bold claim was met with widespread (     ) among economists.",
            SentenceJapanese = "その大胆な主張は経済学者たちの間で広範な懐疑をもって受け止められました。"
        },
        new EikenCardModel
        {
            English = "stigma",
            Japanese = "汚名 / 偏見",
            ExampleSentence = "Public campaigns aim to reduce the stigma surrounding mental health.",
            BlankedSentence = "Public campaigns aim to reduce the (     ) surrounding mental health.",
            SentenceJapanese = "公共キャンペーンはメンタルヘルスを取り巻く偏見を減らすことを目指しています。"
        },
        new EikenCardModel
        {
            English = "subsidy",
            Japanese = "補助金",
            ExampleSentence = "Farmers received a government subsidy to adopt water-saving irrigation.",
            BlankedSentence = "Farmers received a government (     ) to adopt water-saving irrigation.",
            SentenceJapanese = "農家たちは節水灌漑を導入するために政府の補助金を受け取りました。"
        },
        new EikenCardModel
        {
            English = "vulnerable",
            Japanese = "脆弱な",
            ExampleSentence = "Coastal wetlands are especially vulnerable to rising sea levels.",
            BlankedSentence = "Coastal wetlands are especially (     ) to rising sea levels.",
            SentenceJapanese = "沿岸の湿地帯は海面上昇に対して特に脆弱です。"
        },
        new EikenCardModel
        {
            English = "warrant",
            Japanese = "正当化する / 保証する",
            ExampleSentence = "The minor discrepancy did not warrant a full-scale investigation.",
            BlankedSentence = "The minor discrepancy did not (     ) a full-scale investigation.",
            SentenceJapanese = "そのわずかな食い違いは本格的な調査を正当化するほどではありませんでした。"
        },
        new EikenCardModel
        {
            English = "pragmatic",
            Japanese = "実用的な / 現実的な",
            ExampleSentence = "Rather than chasing ideals, the mayor took a pragmatic approach to housing.",
            BlankedSentence = "Rather than chasing ideals, the mayor took a (     ) approach to housing.",
            SentenceJapanese = "理想を追うのではなく、市長は住宅問題に対して現実的なアプローチを取りました。"
        },
        new EikenCardModel
        {
            English = "resilient",
            Japanese = "回復力のある",
            ExampleSentence = "Diversified economies tend to be more resilient during global downturns.",
            BlankedSentence = "Diversified economies tend to be more (     ) during global downturns.",
            SentenceJapanese = "多角化された経済は世界的な景気後退期により強い回復力を示す傾向があります。"
        },
        new EikenCardModel
        {
            English = "arbitrary",
            Japanese = "恣意的な",
            ExampleSentence = "Critics argued that the selection criteria were completely arbitrary.",
            BlankedSentence = "Critics argued that the selection criteria were completely (     ).",
            SentenceJapanese = "批評家たちは選考基準が完全に恣意的であると主張しました。"
        },
        new EikenCardModel
        {
            English = "coherent",
            Japanese = "首尾一貫した",
            ExampleSentence = "She presented a coherent argument supported by historical evidence.",
            BlankedSentence = "She presented a (     ) argument supported by historical evidence.",
            SentenceJapanese = "彼女は歴史的証拠に裏付けられた首尾一貫した主張を提示しました。"
        },
        new EikenCardModel
        {
            English = "unprecedented",
            Japanese = "前例のない",
            ExampleSentence = "The heatwave brought unprecedented temperatures across southern Europe.",
            BlankedSentence = "The heatwave brought (     ) temperatures across southern Europe.",
            SentenceJapanese = "その熱波は南ヨーロッパ全域に前例のない高温をもたらしました。"
        }
    };

    public List<EikenCardModel> Eiken1Cards = new List<EikenCardModel>
    {
        new EikenCardModel
        {
            English = "conciliatory",
            Japanese = "融和的な",
            ExampleSentence = "The diplomat's conciliatory remarks helped defuse a tense border dispute.",
            BlankedSentence = "The diplomat's (     ) remarks helped defuse a tense border dispute.",
            SentenceJapanese = "その外交官の融和的な発言は、緊迫した国境紛争を和らげるのに役立ちました。"
        },
        new EikenCardModel
        {
            English = "abrogate",
            Japanese = "廃止する / 破棄する",
            ExampleSentence = "Historical records show that the treaty was later abrogated by Parliament.",
            BlankedSentence = "Historical records show that the treaty was later (     ) by Parliament.",
            SentenceJapanese = "歴史的記録によると、その条約は後に議会によって破棄されました。"
        },
        new EikenCardModel
        {
            English = "bromidic",
            Japanese = "陳腐な",
            ExampleSentence = "Critics dismissed the keynote speech as bromidic platitudes lacking substance.",
            BlankedSentence = "Critics dismissed the keynote speech as (     ) platitudes lacking substance.",
            SentenceJapanese = "批評家たちはその基調講演を中身のない陳腐な決まり文句だとして退けました。"
        },
        new EikenCardModel
        {
            English = "obfuscate",
            Japanese = "不明瞭にする",
            ExampleSentence = "Overly technical jargon often serves to obfuscate rather than clarify policy.",
            BlankedSentence = "Overly technical jargon often serves to (     ) rather than clarify policy.",
            SentenceJapanese = "過度な専門用語は、政策を明確にするどころか不明瞭にすることがよくあります。"
        },
        new EikenCardModel
        {
            English = "bellicose",
            Japanese = "好戦的な",
            ExampleSentence = "The general's bellicose rhetoric alarmed neighboring countries.",
            BlankedSentence = "The general's (     ) rhetoric alarmed neighboring countries.",
            SentenceJapanese = "その将軍の好戦的な言辞は近隣諸国を警戒させました。"
        },
        new EikenCardModel
        {
            English = "pedantic",
            Japanese = "街学的な",
            ExampleSentence = "His pedantic focus on minor footnotes distracted from the main thesis.",
            BlankedSentence = "His (     ) focus on minor footnotes distracted from the main thesis.",
            SentenceJapanese = "些細な脚注に対する彼の街学的なこだわりは、本論から注意をそらしました。"
        },
        new EikenCardModel
        {
            English = "capricious",
            Japanese = "気まぐれな",
            ExampleSentence = "Mountain weather is notoriously capricious, shifting from sun to sleet within minutes.",
            BlankedSentence = "Mountain weather is notoriously (     ), shifting from sun to sleet within minutes.",
            SentenceJapanese = "山の天気は気まぐれなことで知られ、数分のうちに晴れからみぞれへと変わります。"
        },
        new EikenCardModel
        {
            English = "conflate",
            Japanese = "混同する / 融合する",
            ExampleSentence = "Commentators frequently conflate correlation with direct causation.",
            BlankedSentence = "Commentators frequently (     ) correlation with direct causation.",
            SentenceJapanese = "解説者たちはしばしば相関関係と直接的な因果関係を混同します。"
        },
        new EikenCardModel
        {
            English = "ossify",
            Japanese = "硬直化する",
            ExampleSentence = "Without periodic reform, bureaucratic institutions tend to ossify.",
            BlankedSentence = "Without periodic reform, bureaucratic institutions tend to (     ).",
            SentenceJapanese = "定期的な改革がなければ、官僚組織は硬直化する傾向があります。"
        },
        new EikenCardModel
        {
            English = "prevaricate",
            Japanese = "言い逃れをする",
            ExampleSentence = "When pressed about the missing funds, the official began to prevaricate.",
            BlankedSentence = "When pressed about the missing funds, the official began to (     ).",
            SentenceJapanese = "使途不明金について追及されると、その役人は言い逃れを始めました。"
        },
        new EikenCardModel
        {
            English = "salubrious",
            Japanese = "健康によい",
            ExampleSentence = "Victorian doctors often prescribed a stay in the salubrious mountain air.",
            BlankedSentence = "Victorian doctors often prescribed a stay in the (     ) mountain air.",
            SentenceJapanese = "ヴィクトリア朝の医師たちは、健康によい山の空気の中での滞在をよく処方しました。"
        },
        new EikenCardModel
        {
            English = "parsimonious",
            Japanese = "けちな / 節約家の",
            ExampleSentence = "A parsimonious budget left the museum unable to acquire new works.",
            BlankedSentence = "A (     ) budget left the museum unable to acquire new works.",
            SentenceJapanese = "切り詰められた予算のため、その美術館は新しい作品を収集できませんでした。"
        },
        new EikenCardModel
        {
            English = "inveterate",
            Japanese = "常習的な / 根深い",
            ExampleSentence = "Even in retirement, he remained an inveterate reader of political history.",
            BlankedSentence = "Even in retirement, he remained an (     ) reader of political history.",
            SentenceJapanese = "退職後も、彼は政治史の熱心な愛読家であり続けました。"
        },
        new EikenCardModel
        {
            English = "corroborate",
            Japanese = "裏付ける",
            ExampleSentence = "Independent satellite data corroborated the researchers' findings.",
            BlankedSentence = "Independent satellite data (     ) the researchers' findings.",
            SentenceJapanese = "独立した衛星データが研究者たちの発見を裏付けました。"
        },
        new EikenCardModel
        {
            English = "vindicate",
            Japanese = "無実を証明する / 正当性を立証する",
            ExampleSentence = "Newly released emails ultimately vindicated the whistleblower.",
            BlankedSentence = "Newly released emails ultimately (     ) the whistleblower.",
            SentenceJapanese = "新たに公開されたメールによって、最終的に内部告発者の正当性が立証されました。"
        },
        new EikenCardModel
        {
            English = "expedite",
            Japanese = "迅速に進める",
            ExampleSentence = "Digital customs clearance was introduced to expedite international trade.",
            BlankedSentence = "Digital customs clearance was introduced to (     ) international trade.",
            SentenceJapanese = "国際貿易を迅速に進めるため、デジタル通関手続きが導入されました。"
        },
        new EikenCardModel
        {
            English = "recalcitrant",
            Japanese = "反抗的な / 頑固な",
            ExampleSentence = "Regulators imposed heavy fines on recalcitrant firms that ignored safety rules.",
            BlankedSentence = "Regulators imposed heavy fines on (     ) firms that ignored safety rules.",
            SentenceJapanese = "規制当局は安全規則を無視した反抗的な企業に多額の罰金を科しました。"
        },
        new EikenCardModel
        {
            English = "sycophant",
            Japanese = "追従者 / ごますり",
            ExampleSentence = "Surrounded by sycophants, the executive rarely heard honest criticism.",
            BlankedSentence = "Surrounded by (     ), the executive rarely heard honest criticism.",
            SentenceJapanese = "イエスマンたちに囲まれていたため、その重役は率直な批判をほとんど耳にしませんでした。"
        },
        new EikenCardModel
        {
            English = "ephemeral",
            Japanese = "はかない / 短命な",
            ExampleSentence = "Fame on social media often proves to be ephemeral.",
            BlankedSentence = "Fame on social media often proves to be (     ).",
            SentenceJapanese = "SNSでの名声は、しばしば短命であることが分かります。"
        },
        new EikenCardModel
        {
            English = "quixotic",
            Japanese = "非現実的な / 理想主義すぎる",
            ExampleSentence = "Critics called his plan to build a solar farm in the Arctic quixotic.",
            BlankedSentence = "Critics called his plan to build a solar farm in the Arctic (     ).",
            SentenceJapanese = "批評家たちは北極圏に太陽光発電所を建設するという彼の計画を非現実的だと評しました。"
        },
        new EikenCardModel
        {
            English = "pusillanimous",
            Japanese = "臆病な",
            ExampleSentence = "Voters rejected the candidate's pusillanimous refusal to take a clear stand.",
            BlankedSentence = "Voters rejected the candidate's (     ) refusal to take a clear stand.",
            SentenceJapanese = "有権者たちは明確な立場を取ることを拒むその候補者の臆病な姿勢を退けました。"
        },
        new EikenCardModel
        {
            English = "perspicacious",
            Japanese = "洞察力のある",
            ExampleSentence = "Her perspicacious analysis predicted the currency crisis months early.",
            BlankedSentence = "Her (     ) analysis predicted the currency crisis months early.",
            SentenceJapanese = "彼女の洞察力に富んだ分析は、数か月前に通貨危機を予測していました。"
        },
        new EikenCardModel
        {
            English = "lugubrious",
            Japanese = "悲しげな",
            ExampleSentence = "The cello solo lent a lugubrious tone to the final scene of the film.",
            BlankedSentence = "The cello solo lent a (     ) tone to the final scene of the film.",
            SentenceJapanese = "チェロの独奏が映画の最終シーンに悲しげな趣を添えていました。"
        },
        new EikenCardModel
        {
            English = "obsequious",
            Japanese = "追従的な / へつらう",
            ExampleSentence = "The waiter's obsequious manner made the guests feel uncomfortable.",
            BlankedSentence = "The waiter's (     ) manner made the guests feel uncomfortable.",
            SentenceJapanese = "そのウェイターのへつらうような態度は客たちを居心地悪くさせました。"
        },
        new EikenCardModel
        {
            English = "tendentious",
            Japanese = "偏向した",
            ExampleSentence = "Readers criticized the editorial for its tendentious portrayal of the strike.",
            BlankedSentence = "Readers criticized the editorial for its (     ) portrayal of the strike.",
            SentenceJapanese = "読者たちはその社説がストライキを偏向して描いていると批判しました。"
        },
        new EikenCardModel
        {
            English = "equivocal",
            Japanese = "曖昧な / 両義的な",
            ExampleSentence = "The spokesperson gave an equivocal answer to avoid committing to a timeline.",
            BlankedSentence = "The spokesperson gave an (     ) answer to avoid committing to a timeline.",
            SentenceJapanese = "広報担当者は日程を確約するのを避けるため、曖昧な回答をしました。"
        },
        new EikenCardModel
        {
            English = "disparage",
            Japanese = "見下す / けなす",
            ExampleSentence = "True leaders never disparage the contributions of junior colleagues.",
            BlankedSentence = "True leaders never (     ) the contributions of junior colleagues.",
            SentenceJapanese = "真のリーダーは若手同僚の貢献をけなすようなことは決してしません。"
        },
        new EikenCardModel
        {
            English = "exonerate",
            Japanese = "免責する / 無罪を証明する",
            ExampleSentence = "DNA evidence eventually exonerated the wrongfully convicted man.",
            BlankedSentence = "DNA evidence eventually (     ) the wrongfully convicted man.",
            SentenceJapanese = "DNA鑑定の証拠により、最終的に冤罪で有罪となった男性の無実が証明されました。"
        },
        new EikenCardModel
        {
            English = "hegemony",
            Japanese = "覇権",
            ExampleSentence = "Several emerging economies challenged the country's long-standing trade hegemony.",
            BlankedSentence = "Several emerging economies challenged the country's long-standing trade (     ).",
            SentenceJapanese = "いくつかの新興経済国が、その国の長年にわたる貿易覇権に異議を唱えました。"
        },
        new EikenCardModel
        {
            English = "vicissitude",
            Japanese = "変遷 / 浮沈",
            ExampleSentence = "The family business survived the economic vicissitudes of the twentieth century.",
            BlankedSentence = "The family business survived the economic (     ) of the twentieth century.",
            SentenceJapanese = "その家業は20世紀の経済の浮沈を生き延びました。"
        }
    };

    public List<EikenCardModel> GetListByGradeIndex(int gradeIndex)
    {
        return gradeIndex switch
        {
            0 => Eiken5Cards,
            1 => Eiken4Cards,
            2 => Eiken3Cards,
            3 => EikenPre2Cards,
            4 => Eiken2Cards,
            5 => EikenPre1Cards,
            6 => Eiken1Cards,
            _ => Eiken5Cards
        };
    }

    public List<string> GetChoicesForCard(int gradeIndex, EikenCardModel targetCard, Random rng = null)
    {
        rng ??= new Random();
        var pool = GetListByGradeIndex(gradeIndex);

        var choices = pool
            .Where(c => !string.Equals(c.English, targetCard.English, StringComparison.OrdinalIgnoreCase))
            .OrderBy(_ => rng.Next())
            .Take(3)
            .Select(c => c.English)
            .ToList();

        choices.Add(targetCard.English);
        return choices.OrderBy(_ => rng.Next()).ToList();
    }
}