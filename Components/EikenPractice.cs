using System;
using System.Collections.Generic;
using System.Linq;

namespace EikenPractice
{
    public enum QuestionSection
    {
        VocabularyAndGrammar = 1,
        DialogueCompletion = 2,
        WordOrderConstruction = 3,
        PassageCloze = 4,
        ReadingComprehension = 5
    }

    public class EikenQuestion
    {
        public int Id { get; set; }
        public QuestionSection Section { get; set; }
        public string Passage { get; set; } = string.Empty; // empty when there is no passage
        public string Prompt { get; set; } = string.Empty;
        public string[] Choices { get; set; } = Array.Empty<string>();
        public int CorrectChoiceIndex { get; set; } // 0-based index (0 = Choice 1, 3 = Choice 4)
        public string Explanation { get; set; } = string.Empty;
    }

    public static class EikenGrade5Bank
    {
        public static readonly List<EikenQuestion> Questions = new List<EikenQuestion>
        {
            // =========================================================================
            // SECTION 1: Vocabulary & Grammar (30 Questions - Official Format: 15/test)
            // =========================================================================
            new EikenQuestion
            {
                Id = 101,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "I (   ) a student. I go to Sakura Junior High School.",
                Choices = new[] { "am", "is", "are", "be" },
                CorrectChoiceIndex = 0,
                Explanation = "With the subject 'I', use the be-verb 'am'."
            },
            new EikenQuestion
            {
                Id = 102,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "My sister (   ) tennis after school every Tuesday.",
                Choices = new[] { "play", "plays", "playing", "to play" },
                CorrectChoiceIndex = 1,
                Explanation = "'My sister' is third-person singular in the simple present tense, so add '-s' to 'play'."
            },
            new EikenQuestion
            {
                Id = 103,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "A: What (   ) is it now?\nB: It's seven thirty.",
                Choices = new[] { "day", "color", "time", "sport" },
                CorrectChoiceIndex = 2,
                Explanation = "'What time is it?' asks for the current time."
            },
            new EikenQuestion
            {
                Id = 104,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "There are twelve (   ) in a year.",
                Choices = new[] { "weeks", "days", "hours", "months" },
                CorrectChoiceIndex = 3,
                Explanation = "There are 12 months in a year."
            },
            new EikenQuestion
            {
                Id = 105,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "Ken (   ) like natto, so he never eats it.",
                Choices = new[] { "doesn't", "don't", "isn't", "aren't" },
                CorrectChoiceIndex = 0,
                Explanation = "Use 'doesn't' for negative simple present statements with a third-person singular subject ('Ken')."
            },
            new EikenQuestion
            {
                Id = 106,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "Look at that bird! It is flying high in the (   ).",
                Choices = new[] { "desk", "sky", "river", "box" },
                CorrectChoiceIndex = 1,
                Explanation = "Birds fly high in the 'sky'."
            },
            new EikenQuestion
            {
                Id = 107,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "A: (   ) notebook is this?\nB: It's mine.",
                Choices = new[] { "Who", "Where", "Whose", "When" },
                CorrectChoiceIndex = 2,
                Explanation = "'Whose' asks about ownership ('It's mine')."
            },
            new EikenQuestion
            {
                Id = 108,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "Please (   ) your hands before dinner.",
                Choices = new[] { "read", "run", "sing", "wash" },
                CorrectChoiceIndex = 3,
                Explanation = "'Wash your hands' is the natural collocation before eating."
            },
            new EikenQuestion
            {
                Id = 109,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "My father usually goes to work (   ) train.",
                Choices = new[] { "by", "on", "at", "in" },
                CorrectChoiceIndex = 0,
                Explanation = "Use 'by + mode of transportation' (by train, by bus, by car)."
            },
            new EikenQuestion
            {
                Id = 110,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "A: (   ) you speak French?\nB: Yes, a little.",
                Choices = new[] { "Are", "Can", "Does", "Is" },
                CorrectChoiceIndex = 1,
                Explanation = "'Can you...?' asks about ability."
            },
            new EikenQuestion
            {
                Id = 111,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "This bag is very (   ). I can't carry it alone.",
                Choices = new[] { "cold", "fast", "heavy", "short" },
                CorrectChoiceIndex = 2,
                Explanation = "If a bag is hard to carry, it is 'heavy'."
            },
            new EikenQuestion
            {
                Id = 112,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "We don't have school (   ) Sunday.",
                Choices = new[] { "at", "in", "to", "on" },
                CorrectChoiceIndex = 3,
                Explanation = "Use the preposition 'on' before days of the week."
            },
            new EikenQuestion
            {
                Id = 113,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "Emi is in the kitchen. She is (   ) breakfast now.",
                Choices = new[] { "making", "make", "makes", "made" },
                CorrectChoiceIndex = 0,
                Explanation = "'is + -ing' forms the present progressive for an action happening 'now'."
            },
            new EikenQuestion
            {
                Id = 114,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "A: How (   ) apples do you want?\nB: Three, please.",
                Choices = new[] { "much", "many", "old", "long" },
                CorrectChoiceIndex = 1,
                Explanation = "Use 'How many' with countable plural nouns like 'apples'."
            },
            new EikenQuestion
            {
                Id = 115,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "I like both summer (   ) winter.",
                Choices = new[] { "but", "or", "and", "so" },
                CorrectChoiceIndex = 2,
                Explanation = "'both A and B' pairs two items together."
            },
            new EikenQuestion
            {
                Id = 116,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "A: (   ) is your birthday?\nB: It's October 10.",
                Choices = new[] { "What", "Where", "Who", "When" },
                CorrectChoiceIndex = 3,
                Explanation = "'When' asks about dates and times ('October 10')."
            },
            new EikenQuestion
            {
                Id = 117,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "My brother is very (   ). He always helps people.",
                Choices = new[] { "kind", "hungry", "busy", "early" },
                CorrectChoiceIndex = 0,
                Explanation = "Someone who always helps people is 'kind'."
            },
            new EikenQuestion
            {
                Id = 118,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "A: Do you have (   ) brothers or sisters?\nB: Yes, I have one sister.",
                Choices = new[] { "a", "any", "much", "this" },
                CorrectChoiceIndex = 1,
                Explanation = "Use 'any' with plural nouns in questions ('Do you have any brothers...?')."
            },
            new EikenQuestion
            {
                Id = 119,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "Let's (   ) soccer in the park after lunch.",
                Choices = new[] { "plays", "playing", "play", "to play" },
                CorrectChoiceIndex = 2,
                Explanation = "'Let's' is followed by the base form of the verb ('play')."
            },
            new EikenQuestion
            {
                Id = 120,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "It is very hot today. Please open the (   ).",
                Choices = new[] { "pencil", "shoes", "milk", "window" },
                CorrectChoiceIndex = 3,
                Explanation = "You open a 'window' when the room is hot."
            },
            new EikenQuestion
            {
                Id = 121,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "A: (   ) do you live?\nB: I live in Kyoto.",
                Choices = new[] { "Where", "What", "How", "Whose" },
                CorrectChoiceIndex = 0,
                Explanation = "'Where' asks about a place ('in Kyoto')."
            },
            new EikenQuestion
            {
                Id = 122,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "Mr. Brown teaches (   ) English at school.",
                Choices = new[] { "we", "us", "our", "ours" },
                CorrectChoiceIndex = 1,
                Explanation = "After the verb 'teaches', use the object pronoun 'us'."
            },
            new EikenQuestion
            {
                Id = 123,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "I usually get up (   ) six thirty in the morning.",
                Choices = new[] { "on", "in", "at", "to" },
                CorrectChoiceIndex = 2,
                Explanation = "Use the preposition 'at' before specific clock times ('six thirty')."
            },
            new EikenQuestion
            {
                Id = 124,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "Today is Wednesday. Tomorrow is (   ).",
                Choices = new[] { "Tuesday", "Friday", "Monday", "Thursday" },
                CorrectChoiceIndex = 3,
                Explanation = "The day after Wednesday is 'Thursday'."
            },
            new EikenQuestion
            {
                Id = 125,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "A: How (   ) is this T-shirt?\nB: It's 1,500 yen.",
                Choices = new[] { "much", "many", "tall", "far" },
                CorrectChoiceIndex = 0,
                Explanation = "'How much' asks about price ('1,500 yen')."
            },
            new EikenQuestion
            {
                Id = 126,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "Kumi is a good swimmer. She can swim very (   ).",
                Choices = new[] { "high", "well", "new", "cold" },
                CorrectChoiceIndex = 1,
                Explanation = "'Well' is the adverb modifying 'swim' ('swim very well')."
            },
            new EikenQuestion
            {
                Id = 127,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "My grandmother lives in Hokkaido. I (   ) her every summer.",
                Choices = new[] { "listen", "speak", "visit", "write" },
                CorrectChoiceIndex = 2,
                Explanation = "'Visit' means to go see someone ('visit her every summer')."
            },
            new EikenQuestion
            {
                Id = 128,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "A: Are (   ) your shoes?\nB: Yes, they are.",
                Choices = new[] { "this", "that", "it", "those" },
                CorrectChoiceIndex = 3,
                Explanation = "'Shoes' is plural and matches 'Are' and 'they', so use 'those'."
            },
            new EikenQuestion
            {
                Id = 129,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "Tom is (   ) a letter to his friend in Australia now.",
                Choices = new[] { "writing", "writes", "write", "to write" },
                CorrectChoiceIndex = 0,
                Explanation = "'is + writing' forms the present progressive tense ('now')."
            },
            new EikenQuestion
            {
                Id = 130,
                Section = QuestionSection.VocabularyAndGrammar,
                Prompt = "I have a cat. (   ) name is Tama.",
                Choices = new[] { "It", "Its", "It's", "He" },
                CorrectChoiceIndex = 1,
                Explanation = "Use the possessive determiner 'Its' (without an apostrophe) before 'name'."
            },

            // =========================================================================
            // SECTION 2: Dialogue Completion (20 Questions - Official Format: 5/test)
            // =========================================================================
            new EikenQuestion
            {
                Id = 201,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Nice to meet you, Tom.\nB: (   )",
                Choices = new[]
                {
                    "See you tomorrow.",
                    "I'm twelve years old.",
                    "Yes, I do.",
                    "Nice to meet you, too."
                },
                CorrectChoiceIndex = 3,
                Explanation = "The standard reply to 'Nice to meet you' is 'Nice to meet you, too.'"
            },
            new EikenQuestion
            {
                Id = 202,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Excuse me. Where is the library?\nB: (   )",
                Choices = new[]
                {
                    "It's next to the gym.",
                    "I like reading books.",
                    "At four o'clock.",
                    "No, it isn't."
                },
                CorrectChoiceIndex = 0,
                Explanation = "'Where' asks for a location ('It's next to the gym')."
            },
            new EikenQuestion
            {
                Id = 203,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Thank you for your help, Yumi.\nB: (   )",
                Choices = new[]
                {
                    "Here you are.",
                    "You're welcome.",
                    "Good luck!",
                    "That's too bad."
                },
                CorrectChoiceIndex = 1,
                Explanation = "'You're welcome' is the polite response to 'Thank you'."
            },
            new EikenQuestion
            {
                Id = 204,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: What sport do you like best?\nB: (   )",
                Choices = new[]
                {
                    "Yes, I play every day.",
                    "In the park.",
                    "I like basketball best.",
                    "It's a new ball."
                },
                CorrectChoiceIndex = 2,
                Explanation = "The question asks for a favorite sport ('I like basketball best')."
            },
            new EikenQuestion
            {
                Id = 205,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Are you hungry, Bob?\nB: (   ) Let's eat lunch.",
                Choices = new[]
                {
                    "No, I'm not.",
                    "Yes, I do.",
                    "I'm from Canada.",
                    "Yes, I am."
                },
                CorrectChoiceIndex = 3,
                Explanation = "Answer 'Are you...?' with 'Yes, I am' when agreeing ('Let's eat lunch')."
            },
            new EikenQuestion
            {
                Id = 206,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: How's the weather in London today?\nB: (   )",
                Choices = new[]
                {
                    "It's rainy.",
                    "It's Monday.",
                    "It's 500 yen.",
                    "It's very kind."
                },
                CorrectChoiceIndex = 0,
                Explanation = "'How's the weather?' asks about weather conditions ('It's rainy')."
            },
            new EikenQuestion
            {
                Id = 207,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Can I use your pen?\nB: (   ) Here it is.",
                Choices = new[]
                {
                    "I'm sorry.",
                    "Sure.",
                    "Good night.",
                    "You're right."
                },
                CorrectChoiceIndex = 1,
                Explanation = "'Sure' grants permission before handing over the pen."
            },
            new EikenQuestion
            {
                Id = 208,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Happy birthday, Lisa! This present is for you.\nB: (   )",
                Choices = new[]
                {
                    "Happy New Year!",
                    "Me, too.",
                    "Oh, thank you so much!",
                    "I'm fine, thank you."
                },
                CorrectChoiceIndex = 2,
                Explanation = "Thanking someone is the natural reaction to receiving a birthday gift."
            },
            new EikenQuestion
            {
                Id = 209,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Who is that boy under the tree?\nB: (   )",
                Choices = new[]
                {
                    "It's a big tree.",
                    "He's twelve.",
                    "In the classroom.",
                    "He's my brother, Ken."
                },
                CorrectChoiceIndex = 3,
                Explanation = "'Who' asks for a person's identity ('He's my brother, Ken')."
            },
            new EikenQuestion
            {
                Id = 210,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Let's go to the zoo this Saturday.\nB: (   )",
                Choices = new[]
                {
                    "That's a good idea!",
                    "Yes, please.",
                    "I'm a student.",
                    "Nice to see you."
                },
                CorrectChoiceIndex = 0,
                Explanation = "'That's a good idea!' accepts a 'Let's...' suggestion."
            },
            new EikenQuestion
            {
                Id = 211,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: How do you go to school, Ken?\nB: (   )",
                Choices = new[]
                {
                    "At eight o'clock.",
                    "By bike.",
                    "In the morning.",
                    "Yes, I do."
                },
                CorrectChoiceIndex = 1,
                Explanation = "'How do you go...?' asks about means of transportation ('By bike')."
            },
            new EikenQuestion
            {
                Id = 212,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: What time does the movie start?\nB: (   )",
                Choices = new[]
                {
                    "It's very interesting.",
                    "On Sunday.",
                    "At two thirty.",
                    "In Tokyo."
                },
                CorrectChoiceIndex = 2,
                Explanation = "'What time' asks for a specific time ('At two thirty')."
            },
            new EikenQuestion
            {
                Id = 213,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Do you want some orange juice?\nB: (   ) I'm thirsty.",
                Choices = new[]
                {
                    "No, thank you.",
                    "You're welcome.",
                    "See you later.",
                    "Yes, please."
                },
                CorrectChoiceIndex = 3,
                Explanation = "'Yes, please' politely accepts an offer of food or drink."
            },
            new EikenQuestion
            {
                Id = 214,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Where are you from, Emma?\nB: (   )",
                Choices = new[]
                {
                    "I'm from New Zealand.",
                    "I'm eleven.",
                    "I like music.",
                    "It's sunny today."
                },
                CorrectChoiceIndex = 0,
                Explanation = "'Where are you from?' asks about hometown or country ('I'm from New Zealand')."
            },
            new EikenQuestion
            {
                Id = 215,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Whose cap is on the sofa?\nB: (   )",
                Choices = new[]
                {
                    "It's blue.",
                    "It's Takeshi's.",
                    "On the table.",
                    "Yes, it is."
                },
                CorrectChoiceIndex = 1,
                Explanation = "'Whose cap' asks who owns the cap ('It's Takeshi's')."
            },
            new EikenQuestion
            {
                Id = 216,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: How old is your little brother?\nB: (   )",
                Choices = new[]
                {
                    "He's fine.",
                    "He's in the kitchen.",
                    "He's seven.",
                    "He's tall."
                },
                CorrectChoiceIndex = 2,
                Explanation = "'How old' asks for age ('He's seven')."
            },
            new EikenQuestion
            {
                Id = 217,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Look at that big dog!\nB: (   ) Is it yours?",
                Choices = new[]
                {
                    "Good morning.",
                    "I'm sorry.",
                    "Here you are.",
                    "Wow, it's cute!"
                },
                CorrectChoiceIndex = 3,
                Explanation = "'Wow, it's cute!' is a natural reaction before asking 'Is it yours?'."
            },
            new EikenQuestion
            {
                Id = 218,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: What day is it today?\nB: (   )",
                Choices = new[]
                {
                    "It's Friday.",
                    "It's May 5.",
                    "It's ten o'clock.",
                    "It's cloudy."
                },
                CorrectChoiceIndex = 0,
                Explanation = "'What day is it?' asks for the day of the week ('It's Friday')."
            },
            new EikenQuestion
            {
                Id = 219,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Can you cook curry, Mika?\nB: (   ) My father teaches me.",
                Choices = new[]
                {
                    "No, I don't.",
                    "Yes, I can.",
                    "Yes, I am.",
                    "No, it isn't."
                },
                CorrectChoiceIndex = 1,
                Explanation = "Answer 'Can you...?' with 'Yes, I can' when the context shows ability."
            },
            new EikenQuestion
            {
                Id = 220,
                Section = QuestionSection.DialogueCompletion,
                Prompt = "A: Goodbye, Ms. Green. Have a nice weekend!\nB: (   )",
                Choices = new[]
                {
                    "Nice to meet you.",
                    "I'm from America.",
                    "Thank you. You, too!",
                    "Yes, please."
                },
                CorrectChoiceIndex = 2,
                Explanation = "Reply to 'Have a nice weekend!' with 'Thank you. You, too!'."
            },

            // =========================================================================
            // SECTION 3: Word Order Construction (20 Questions - Official Format: 5/test)
            // Matches Eiken Grade 5 Part 3: rearrange 4 scrambled words using the
            // Japanese translation clue, then identify the 1st and 3rd words.
            // =========================================================================
            new EikenQuestion
            {
                Id = 301,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「私は毎日英語を勉強します。」\nI (  1  ) (  2  ) (  3  ) (  4  ).\nWords: [ day / English / study / every ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "every - study",
                    "study - every",
                    "English - day",
                    "day - English"
                },
                CorrectChoiceIndex = 1,
                Explanation = "Correct order: I (1: study) (2: English) (3: every) (4: day)."
            },
            new EikenQuestion
            {
                Id = 302,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「あなたはピアノを弾けますか。」\n(  1  ) (  2  ) (  3  ) (  4  ) piano?\nWords: [ play / can / the / you ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "play - Can",
                    "you - the",
                    "Can - play",
                    "the - you"
                },
                CorrectChoiceIndex = 2,
                Explanation = "Correct order: (1: Can) (2: you) (3: play) (4: the) piano?"
            },
            new EikenQuestion
            {
                Id = 303,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「あれはあなたの新しい自転車ですか。」\nIs (  1  ) (  2  ) (  3  ) (  4  )?\nWords: [ new / your / that / bike ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "new - that",
                    "your - bike",
                    "bike - your",
                    "that - new"
                },
                CorrectChoiceIndex = 3,
                Explanation = "Correct order: Is (1: that) (2: your) (3: new) (4: bike)?"
            },
            new EikenQuestion
            {
                Id = 304,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「トムはポップ音楽を聴くことが好きです。」\nTom (  1  ) (  2  ) (  3  ) (  4  ) music.\nWords: [ to / likes / listening / pop ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "likes - to",
                    "to - likes",
                    "listening - pop",
                    "pop - listening"
                },
                CorrectChoiceIndex = 0,
                Explanation = "Correct order: Tom (1: likes) (2: listening) (3: to) (4: pop) music."
            },
            new EikenQuestion
            {
                Id = 305,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「机の上に2冊の本があります。」\nThere (  1  ) (  2  ) (  3  ) (  4  ) the desk.\nWords: [ books / on / two / are ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "books - are",
                    "are - books",
                    "two - on",
                    "on - two"
                },
                CorrectChoiceIndex = 1,
                Explanation = "Correct order: There (1: are) (2: two) (3: books) (4: on) the desk."
            },
            new EikenQuestion
            {
                Id = 306,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「彼はとても速く走ることができます。」\nHe (  1  ) (  2  ) (  3  ) (  4  ).\nWords: [ fast / run / very / can ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "very - can",
                    "run - fast",
                    "can - very",
                    "fast - run"
                },
                CorrectChoiceIndex = 2,
                Explanation = "Correct order: He (1: can) (2: run) (3: very) (4: fast)."
            },
            new EikenQuestion
            {
                Id = 307,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「あなたは何時に起きますか。」\nWhat (  1  ) (  2  ) (  3  ) (  4  ) up?\nWords: [ get / time / you / do ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "you - time",
                    "do - get",
                    "get - do",
                    "time - you"
                },
                CorrectChoiceIndex = 3,
                Explanation = "Correct order: What (1: time) (2: do) (3: you) (4: get) up?"
            },
            new EikenQuestion
            {
                Id = 308,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「私はかわいい犬を2匹飼っています。」\nI (  1  ) (  2  ) (  3  ) (  4  ).\nWords: [ dogs / two / have / cute ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "have - cute",
                    "cute - have",
                    "two - dogs",
                    "dogs - two"
                },
                CorrectChoiceIndex = 0,
                Explanation = "Correct order: I (1: have) (2: two) (3: cute) (4: dogs)."
            },
            new EikenQuestion
            {
                Id = 309,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「私の母は今テレビを見ています。」\nMy mother (  1  ) (  2  ) (  3  ) (  4  ).\nWords: [ TV / watching / now / is ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "TV - is",
                    "is - TV",
                    "watching - now",
                    "now - watching"
                },
                CorrectChoiceIndex = 1,
                Explanation = "Correct order: My mother (1: is) (2: watching) (3: TV) (4: now)."
            },
            new EikenQuestion
            {
                Id = 310,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「この赤いりんごを食べないでください。」\n(  1  ) (  2  ) (  3  ) (  4  ) apple.\nWords: [ eat / don't / this / red ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "this - Don't",
                    "eat - red",
                    "Don't - this",
                    "red - eat"
                },
                CorrectChoiceIndex = 2,
                Explanation = "Correct order: (1: Don't) (2: eat) (3: this) (4: red) apple."
            },
            new EikenQuestion
            {
                Id = 311,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「あなたは放課後何をしますか。」\nWhat (  1  ) (  2  ) (  3  ) (  4  ) school?\nWords: [ after / you / do / do ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "do - do",
                    "you - after",
                    "after - you",
                    "do - do"
                },
                CorrectChoiceIndex = 3,
                Explanation = "Correct order: What (1: do) (2: you) (3: do) (4: after) school?"
            },
            new EikenQuestion
            {
                Id = 312,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「私たちの学校には大きな図書館があります。」\nOur school (  1  ) (  2  ) (  3  ) (  4  ).\nWords: [ big / has / library / a ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "has - big",
                    "big - has",
                    "a - library",
                    "library - a"
                },
                CorrectChoiceIndex = 0,
                Explanation = "Correct order: Our school (1: has) (2: a) (3: big) (4: library)."
            },
            new EikenQuestion
            {
                Id = 313,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「ケンは今公園で走っていますか。」\nIs (  1  ) (  2  ) (  3  ) (  4  ) park now?\nWords: [ running / the / Ken / in ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "in - Ken",
                    "Ken - in",
                    "running - the",
                    "the - running"
                },
                CorrectChoiceIndex = 1,
                Explanation = "Correct order: Is (1: Ken) (2: running) (3: in) (4: the) park now?"
            },
            new EikenQuestion
            {
                Id = 314,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「あの背の高い男性は誰ですか。」\nWho (  1  ) (  2  ) (  3  ) (  4  )?\nWords: [ tall / is / man / that ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "tall - is",
                    "that - man",
                    "is - tall",
                    "man - that"
                },
                CorrectChoiceIndex = 2,
                Explanation = "Correct order: Who (1: is) (2: that) (3: tall) (4: man)?"
            },
            new EikenQuestion
            {
                Id = 315,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「私は毎週土曜日にテニスをします。」\nI (  1  ) (  2  ) (  3  ) (  4  ).\nWords: [ Saturdays / play / on / tennis ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "on - play",
                    "tennis - Saturdays",
                    "Saturdays - tennis",
                    "play - on"
                },
                CorrectChoiceIndex = 3,
                Explanation = "Correct order: I (1: play) (2: tennis) (3: on) (4: Saturdays)."
            },
            new EikenQuestion
            {
                Id = 316,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「テーブルの上にいくつかのみかんがあります。」\nThere (  1  ) (  2  ) (  3  ) (  4  ) the table.\nWords: [ oranges / on / some / are ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "are - oranges",
                    "oranges - are",
                    "some - on",
                    "on - some"
                },
                CorrectChoiceIndex = 0,
                Explanation = "Correct order: There (1: are) (2: some) (3: oranges) (4: on) the table."
            },
            new EikenQuestion
            {
                Id = 317,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「あなたはどの季節が一番好きですか。」\nWhich (  1  ) (  2  ) (  3  ) (  4  ) best?\nWords: [ like / do / season / you ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "you - season",
                    "season - you",
                    "do - like",
                    "like - do"
                },
                CorrectChoiceIndex = 1,
                Explanation = "Correct order: Which (1: season) (2: do) (3: you) (4: like) best?"
            },
            new EikenQuestion
            {
                Id = 318,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「私の父は日曜日に車を洗います。」\nMy father (  1  ) (  2  ) (  3  ) (  4  ) Sundays.\nWords: [ car / washes / on / his ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "car - washes",
                    "his - on",
                    "washes - car",
                    "on - his"
                },
                CorrectChoiceIndex = 2,
                Explanation = "Correct order: My father (1: washes) (2: his) (3: car) (4: on) Sundays."
            },
            new EikenQuestion
            {
                Id = 319,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「お昼ごはんにサンドイッチを食べましょう。」\nLet's (  1  ) (  2  ) (  3  ) (  4  ).\nWords: [ lunch / eat / for / sandwiches ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "for - eat",
                    "sandwiches - lunch",
                    "lunch - sandwiches",
                    "eat - for"
                },
                CorrectChoiceIndex = 3,
                Explanation = "Correct order: Let's (1: eat) (2: sandwiches) (3: for) (4: lunch)."
            },
            new EikenQuestion
            {
                Id = 320,
                Section = QuestionSection.WordOrderConstruction,
                Prompt = "Put the words in order: 「あなたはどこでその新しいカバンを買いましたか。」\nWhere (  1  ) (  2  ) (  3  ) (  4  ) new bag?\nWords: [ buy / you / that / did ]\nWhich choice gives ( 1 ) and ( 3 )?",
                Choices = new[]
                {
                    "did - buy",
                    "buy - did",
                    "you - that",
                    "that - you"
                },
                CorrectChoiceIndex = 0,
                Explanation = "Correct order: Where (1: did) (2: you) (3: buy) (4: that) new bag?"
            }
        };

        /// <summary>
        /// Generates a randomized 25-question Eiken Grade 5 reading mock test
        /// (15 Vocabulary/Grammar, 5 Dialogue Completion, 5 Word Order).
        /// </summary>
        public static List<EikenQuestion> GenerateMockTest(int? seed = null)
        {
            var rng = seed.HasValue ? new Random(seed.Value) : new Random();

            var part1 = Questions
                .Where(q => q.Section == QuestionSection.VocabularyAndGrammar)
                .OrderBy(_ => rng.Next())
                .Take(15);

            var part2 = Questions
                .Where(q => q.Section == QuestionSection.DialogueCompletion)
                .OrderBy(_ => rng.Next())
                .Take(5);

            var part3 = Questions
                .Where(q => q.Section == QuestionSection.WordOrderConstruction)
                .OrderBy(_ => rng.Next())
                .Take(5);

            return part1.Concat(part2).Concat(part3).ToList();
        }
    }
}

// =============================================================================
// EXPANSION: Grades 4, 3, Pre-2, Pre-2 Plus, 2, Pre-1, 1
// Original practice material written in the style of the reading section.
// One full-length set per grade. Not official Eiken questions.
//
// Item format:  "prompt|correct|wrong|wrong|wrong|explanation"
// The correct answer is always listed first here; GenerateMockTest shuffles it.
// =============================================================================
namespace EikenPractice
{
    public enum EikenGrade { Grade5, Grade4, Grade3, Pre2, Pre2Plus, Grade2, Pre1, Grade1 }

    public static class EikenExam
    {
        private static readonly Dictionary<EikenGrade, List<EikenQuestion>> Bank = BuildBank();

        public static IReadOnlyList<EikenQuestion> GetQuestions(EikenGrade grade) => Bank[grade];

        /// <summary>
        /// Builds a reading mock test in official section order. Questions and choices
        /// are shuffled; questions sharing a passage stay together and in order.
        /// Draws the official number of questions from the bank for each section.
        /// </summary>
        public static List<EikenQuestion> GenerateMockTest(EikenGrade grade, int? seed = null)
        {
            var rng = seed.HasValue ? new Random(seed.Value) : new Random();
            IEnumerable<EikenQuestion> source = grade == EikenGrade.Grade5
                ? EikenGrade5Bank.GenerateMockTest(seed)
                : Bank[grade];

            // Conversation and grammar at these levels are extra practice only.
            if (grade >= EikenGrade.Pre2Plus)
                source = source.Where(q => q.Section != QuestionSection.DialogueCompletion &&
                                           q.Section != QuestionSection.WordOrderConstruction);

            return source
                .GroupBy(q => q.Section)
                .OrderBy(g => (int)g.Key == 5 ? 99 : (int)g.Key == 4 ? 98 : (int)g.Key)
                .SelectMany(g => g.Key == QuestionSection.PassageCloze || g.Key == QuestionSection.ReadingComprehension
                    ? g.AsEnumerable()
                    : g.OrderBy(_ => rng.Next()).Take(MockCount(g.Key, g.Count())).ToList())
                .Select(q => ShuffleChoices(q, rng))
                .ToList();
        }

        // Dialogue and word-order sections are 5 questions long in a real test.
        private static int MockCount(QuestionSection section, int available) =>
            section == QuestionSection.VocabularyAndGrammar ? available : 5;

        // Returns a copy, so the question bank itself is never modified.
        private static EikenQuestion ShuffleChoices(EikenQuestion q, Random rng)
        {
            var order = Enumerable.Range(0, q.Choices.Length).OrderBy(_ => rng.Next()).ToArray();
            return new EikenQuestion
            {
                Id = q.Id,
                Section = q.Section,
                Passage = q.Passage,
                Prompt = q.Prompt,
                Choices = order.Select(i => q.Choices[i]).ToArray(),
                CorrectChoiceIndex = Array.IndexOf(order, q.CorrectChoiceIndex),
                Explanation = q.Explanation
            };
        }

        private static Dictionary<EikenGrade, List<EikenQuestion>> BuildBank()
        {
            var bank = new Dictionary<EikenGrade, List<EikenQuestion>>
            {
                [EikenGrade.Grade5] = EikenGrade5Bank.Questions
            };
            bank[EikenGrade.Grade4] = Grade4();
            bank[EikenGrade.Grade3] = Grade3();
            bank[EikenGrade.Pre2] = Pre2();
            bank[EikenGrade.Pre2Plus] = Pre2Plus();
            bank[EikenGrade.Grade2] = Grade2();
            bank[EikenGrade.Pre1] = Pre1();
            bank[EikenGrade.Grade1] = Grade1();
            return bank;
        }

        private sealed class SetBuilder
        {
            public readonly List<EikenQuestion> Items = new List<EikenQuestion>();
            private int _nextId;

            public SetBuilder(int firstId) => _nextId = firstId;

            private void Add(QuestionSection section, string passage, string spec)
            {
                var p = spec.Split('|');
                if (p.Length != 6) throw new FormatException("Bad item: " + spec);
                Items.Add(new EikenQuestion
                {
                    Id = _nextId++,
                    Section = section,
                    Passage = passage,
                    Prompt = p[0],
                    Choices = new[] { p[1], p[2], p[3], p[4] },
                    CorrectChoiceIndex = 0,
                    Explanation = p[5]
                });
            }

            public void Vocab(params string[] items)
            {
                foreach (var s in items) Add(QuestionSection.VocabularyAndGrammar, "", s);
            }

            public void Dialogue(params string[] items)
            {
                foreach (var s in items) Add(QuestionSection.DialogueCompletion, "", s);
            }

            // Extra grammar practice for Pre-2 Plus and above (not on the real test).
            // Shares the hub's "Grammar" study type with word order.
            public void Grammar(params string[] items)
            {
                foreach (var s in items) Add(QuestionSection.WordOrderConstruction, "", s);
            }

            public void Cloze(string passage, params string[] items)
            {
                foreach (var s in items) Add(QuestionSection.PassageCloze, passage, s);
            }

            public void Reading(string passage, params string[] items)
            {
                foreach (var s in items) Add(QuestionSection.ReadingComprehension, passage, s);
            }

            private static string Capitalize(string text) => char.ToUpper(text[0]) + text.Substring(1);

            // Grade 4 word order: five parts given in the CORRECT order, separated by '/'.
            // The learner picks the 2nd and 4th. Choices are derived automatically.
            public void WordOrder(string japanese, string before, string parts, string after)
            {
                var w = parts.Split('/');
                string Pair(int a, int b) => w[a] + " - " + w[b];
                var shown = w.OrderBy(x => x, StringComparer.OrdinalIgnoreCase);
                Items.Add(new EikenQuestion
                {
                    Id = _nextId++,
                    Section = QuestionSection.WordOrderConstruction,
                    Prompt = "Put the words in order: 「" + japanese + "」\n" + before +
                             " (  1  ) (  2  ) (  3  ) (  4  ) (  5  ) " + after +
                             "\nWords: [ " + string.Join(" / ", shown) + " ]\nWhich choice gives ( 2 ) and ( 4 )?",
                    Choices = new[] { Pair(1, 3), Pair(3, 1), Pair(0, 2), Pair(2, 4) },
                    CorrectChoiceIndex = 0,
                    Explanation = "Correct order: " + Capitalize((before + " " + string.Join(" ", w)).Trim()) +
                                  (after == "." || after == "?" ? after : " " + after)
                });
            }
        }

        // =====================================================================
        // GRADE 4  (35: 15 vocabulary, 5 dialogue, 5 word order, 10 reading)
        // =====================================================================
        private static List<EikenQuestion> Grade4()
        {
            var s = new SetBuilder(4001);
            s.Vocab(
                "I (   ) to the library yesterday.|went|go|goes|going|'Yesterday' needs the past tense.",
                "My uncle is a (   ). He works at a hospital.|doctor|farmer|pilot|singer|Doctors work at hospitals.",
                "It was raining, so I took my (   ) with me.|umbrella|racket|camera|dictionary|An umbrella is for rain.",
                "Yuki is (   ) than her brother.|taller|tall|tallest|more tall|'than' takes the comparative.",
                "I want (   ) a nurse in the future.|to be|be|being|am|'want to' plus the base verb.",
                "A: Did you (   ) your homework?\nB: Yes, I did.|finish|finished|finishing|finishes|After 'did', use the base form.",
                "We will have a party (   ) Friday evening.|on|in|at|of|Use 'on' with a specific day's evening.",
                "My favorite (   ) is science because I like experiments.|subject|season|station|color|Science is a school subject.",
                "Please be (   ) in the museum.|quiet|hungry|sunny|delicious|Museums ask visitors to be quiet.",
                "Ken enjoys (   ) pictures of birds.|taking|take|took|to take|'enjoy' is followed by -ing.",
                "A: Why are you so (   )?\nB: I ran all the way here.|tired|free|famous|useful|Running makes you tired.",
                "You must (   ) off your shoes here.|take|make|get|have|'take off' means remove.",
                "This is the (   ) interesting book in the library.|most|more|much|many|'the most' forms the superlative.",
                "I was watching TV (   ) my mother came home.|when|but|or|than|'when' links the two past events.",
                "Tokyo is a very big (   ).|city|hobby|meal|lesson|Tokyo is a city.");
            s.Dialogue(
                "A: Would you like some more cake?\nB: (   ) I'm full.|No, thank you.|Yes, please.|Here you are.|Me, too.|Being full means refusing politely.",
                "A: Hello. May I speak to Ann, please?\nB: (   ) I'll get her.|Just a minute.|You're welcome.|I'm just looking.|Good luck.|A standard telephone phrase.",
                "A: How was your trip to Okinawa?\nB: (   )|It was a lot of fun.|By plane.|For three days.|Next week.|'How was' asks for an impression.",
                "A: May I help you?\nB: (   )|I'm looking for a cap.|Yes, you may go.|I'm fine, and you?|It's my pleasure.|A shopper states what they want.",
                "A: I have a bad cold.\nB: (   )|That's too bad.|That's great.|Sounds like fun.|Congratulations.|This shows sympathy.");
            s.WordOrder("私は夕食の後で宿題をするつもりです。", "I", "will/do/my homework/after/dinner", ".");
            s.WordOrder("この本はあの本よりおもしろいです。", "This book", "is/more/interesting/than/that one", ".");
            s.WordOrder("駅への行き方を教えてください。", "Please", "tell/me/how to/get to/the station", ".");
            s.WordOrder("あなたは昨日何時に寝ましたか。", "What", "time/did/you/go/to bed", "yesterday?");
            s.WordOrder("彼はクラスでいちばん速く走ります。", "He", "runs/the/fastest/in/his class", ".");

            s.Reading(@"NOTICE: Green Park Summer Concert
Date: Saturday, August 8
Time: 4:00 p.m. to 6:00 p.m.
Place: In front of the fountain
The concert is free. Please bring something to sit on.
If it rains, the concert will be held in the City Hall.",
                "Where will the concert be if it rains?|In the City Hall.|In front of the fountain.|At a school.|In a restaurant.|See the last line.",
                "What should people bring?|Something to sit on.|Money for tickets.|A musical instrument.|Their lunch.|The notice asks for something to sit on.");
            s.Reading(@"From: Mika   To: Ellen
Hi Ellen, my family is going to the aquarium this Sunday. Can you come with us? We will leave my house at 9:00.

From: Ellen   To: Mika
Hi Mika, I'd love to! I have a piano lesson on Sunday, but it was moved to Monday. I will come to your house at 8:45. I want to see the penguins.",
                "Where is Mika's family going on Sunday?|To the aquarium.|To the zoo.|To a piano concert.|To Ellen's house.|Stated in Mika's email.",
                "When is Ellen's piano lesson now?|On Monday.|On Sunday.|On Saturday.|On Friday.|It was moved to Monday.",
                "What time will Ellen arrive at Mika's house?|8:45.|9:00.|8:00.|9:15.|Ellen says 8:45.");
            s.Reading(@"Daiki's New Hobby
Last spring, Daiki's grandfather gave him some tomato seeds. Daiki had never grown anything before. He put the seeds in small pots near the window and gave them water every morning. In May, he moved the plants to the garden. Some leaves turned yellow, so he asked his grandfather for help. His grandfather said Daiki was giving them too much water. After that, Daiki watered them less. In July, he picked many red tomatoes. His mother used them to make soup. Next year, Daiki wants to grow carrots too.",
                "Who gave Daiki the seeds?|His grandfather.|His mother.|His teacher.|His friend.|First sentence.",
                "Where did Daiki first put the seeds?|In pots near the window.|In the garden.|In his school.|In a box outside.|He started them indoors.",
                "Why did some leaves turn yellow?|The plants got too much water.|The plants got no sun.|It was too cold in July.|Insects ate them.|His grandfather explained this.",
                "What did Daiki's mother make?|Soup.|Salad.|Pizza.|Juice.|She made soup.",
                "What does Daiki want to do next year?|Grow carrots too.|Stop gardening.|Sell tomatoes.|Visit a farm.|Last sentence.");
            s.Dialogue(
                "A: What time do you usually go to bed?\nB: (   )|At about ten.|For eight hours.|In my room.|Yes, I do.|'What time' asks for a time.",
                "A: Where did you buy that bag?\nB: (   )|At the station store.|Last Sunday.|It's 2,000 yen.|My mother did.|'Where' asks for a place.",
                "A: Can you help me carry these boxes?\nB: (   )|Sure, no problem.|Yes, you can.|Here you are.|I'm fine, thanks.|Agreeing to help.",
                "A: How long did you stay in Kyoto?\nB: (   )|For five days.|Five times.|At five o'clock.|Five kilometers.|'How long' asks for duration.",
                "A: Who made this cake?\nB: (   )|My sister did.|Yes, it is.|In the kitchen.|It's delicious.|'Who' asks for a person.",
                "A: Are you free this afternoon?\nB: (   ) I have soccer practice.|Sorry, I'm not.|Yes, I am.|That's great.|Of course.|Practice means being busy.",
                "A: Which bus goes to the zoo?\nB: (   )|Take bus number seven.|It takes an hour.|I like the zoo.|By train.|'Which bus' asks for a choice of bus.",
                "A: Why were you late for school?\nB: (   )|Because I got up late.|At nine o'clock.|I was in class.|No, I wasn't.|'Why' is answered with 'Because'.",
                "A: Let's play tennis after school.\nB: (   ) I don't have my racket.|I'm sorry, I can't.|That sounds fun.|OK, let's.|Good idea.|No racket means declining.",
                "A: How often do you visit your grandmother?\nB: (   )|Once a month.|For a week.|By car.|Last night.|'How often' asks for frequency.",
                "A: Did you enjoy the concert?\nB: (   ) The music was great.|Yes, very much.|No, not at all.|I didn't go.|Not yet.|The praise shows enjoyment.",
                "A: What's the matter, Jim?\nB: (   )|I lost my key.|It's a fine day.|I'm twelve.|That's right.|The question asks about a problem.",
                "A: Whose dictionary is this?\nB: (   )|I think it's Sara's.|It's on the desk.|It's very useful.|Yes, it is.|'Whose' asks for the owner.",
                "A: Would you like to come to my house?\nB: (   ) What time?|I'd love to.|I'm afraid not.|No, I wouldn't.|You're welcome.|Asking the time shows acceptance.",
                "A: How is your new class?\nB: (   )|I like it a lot.|It's Class B.|On the second floor.|At eight thirty.|'How is' asks for an opinion.");
            s.WordOrder("私は毎朝犬を散歩させます。", "I", "walk/my dog/in/the park/every morning", ".");
            s.WordOrder("あなたは今日の午後何をするつもりですか。", "What", "are/you/going/to do/this afternoon", "?");
            s.WordOrder("彼女はピアノをとても上手に弾くことができます。", "She", "can/play/the piano/very/well", ".");
            s.WordOrder("私の兄は車の運転の仕方を知っています。", "My brother", "knows/how/to/drive/a car", ".");
            s.WordOrder("富士山は日本のどの山よりも高いです。", "Mt. Fuji", "is/higher/than/any other/mountain in Japan", ".");
            s.WordOrder("この公園ではサッカーをしてはいけません。", "You", "must/not/play/soccer/in this park", ".");
            s.WordOrder("窓を開けてもいいですか。", "", "may/I/open/the/window", "?");
            s.WordOrder("私は彼に駅で会いました。", "I", "met/him/at/the/station", ".");
            s.WordOrder("母は私に部屋を掃除するように言いました。", "My mother", "told/me/to/clean/my room", ".");
            s.WordOrder("一緒に昼食を食べませんか。", "", "why/don't/we/have/lunch together", "?");
            s.WordOrder("彼は本を読むのが大好きです。", "He", "likes/reading/books/very/much", ".");
            s.WordOrder("明日は雨が降るでしょう。", "", "it/will/be/rainy/tomorrow", ".");
            s.WordOrder("あなたは昨年京都に行きましたか。", "Did", "you/go/to/Kyoto/last year", "?");
            s.WordOrder("テーブルの上にコップが三つありました。", "There", "were/three/cups/on/the table", ".");
            s.WordOrder("私は宿題をするために早く起きました。", "I", "got up/early/to/do/my homework", ".");
            return s.Items;
        }

        // =====================================================================
        // GRADE 3  (30: 15 vocabulary, 5 dialogue, 10 reading)
        // =====================================================================
        private static List<EikenQuestion> Grade3()
        {
            var s = new SetBuilder(3001);
            s.Vocab(
                "I have (   ) been to Nara twice.|already|yet|ever|yesterday|'already been ... twice' fits an affirmative perfect.",
                "The window was (   ) by the strong wind.|broken|break|broke|breaking|Passive: was plus past participle.",
                "Do you know the girl (   ) is singing on the stage?|who|which|whose|what|'who' is the subject relative for people.",
                "My grandfather has lived here (   ) 1980.|since|for|during|from|'since' marks a starting point.",
                "We had to (   ) the game because of the typhoon.|cancel|invite|borrow|collect|A typhoon causes cancellation.",
                "English is (   ) in many countries.|spoken|speaking|speak|spoke|Passive voice.",
                "It is important (   ) us to protect nature.|for|of|to|with|'It is ... for someone to do'.",
                "The science museum is (   ) for its space exhibits.|famous|afraid|absent|careful|'famous for' means well known for.",
                "Could you tell me where (   )?|the station is|is the station|the station be|is station|Indirect questions use statement order.",
                "She practiced hard, so her dream finally came (   ).|true|real|right|sure|'come true' is the set phrase.",
                "The boy (   ) the blue jacket is my cousin.|wearing|wears|wore|is wearing|A participle phrase modifies 'boy'.",
                "I'm looking forward to (   ) you again.|seeing|see|saw|seen|'look forward to' takes -ing.",
                "You should ask your parents for (   ) before you join.|permission|population|temperature|information desk|You ask for permission.",
                "This box is too heavy for me (   ).|to carry|carrying|carry|carried|'too ... to' structure.",
                "If it (   ) fine tomorrow, we'll go hiking.|is|will be|was|would be|Use present tense in a future 'if' clause.");
            s.Dialogue(
                "A: I'm going to be in the speech contest tomorrow.\nB: Really? (   )|Good luck.|That's too bad.|No, thank you.|Help yourself.|Wishing success.",
                "A: How long does it take to get to the airport?\nB: (   )|About forty minutes.|Twice a week.|About ten kilometers.|At seven o'clock.|'How long' asks for duration.",
                "A: Why don't we have pizza tonight?\nB: (   ) I had it for lunch.|I'd rather not.|That's a great idea.|Yes, let's.|I'd love some.|Having had it at lunch signals refusal.",
                "A: Excuse me, I think this is my seat.\nB: (   ) I'll move.|Oh, I'm sorry.|Congratulations.|You're welcome.|Take care.|Apologizing before moving.",
                "A: Have you finished the report?\nB: (   ) I need one more hour.|Not yet.|Yes, already.|Never mind.|So do I.|More time is needed.");
            s.Reading(@"Riverside Library: Volunteers Wanted
We need high school and junior high students to read picture books to young children.
When: Every second Saturday, 10:00-11:30
Training: One meeting on April 4
To apply, give a form to the front desk by March 25. Forms are available at the desk or on our website.",
                "What will volunteers do?|Read picture books to children.|Clean the library.|Repair old books.|Teach computer classes.|Stated in the first line.",
                "What must applicants do by March 25?|Hand in a form at the front desk.|Attend the training.|Read a picture book.|Call a teacher.|Deadline for the form.");
            s.Reading(@"Dear Mr. Carter,
Thank you for showing our class around your bakery last Tuesday. I was surprised that you start work at three in the morning. I also enjoyed making my own roll. I took it home, and my father said it was very good. I have a question. How did you decide to become a baker? We are writing about jobs, and I would like to include your answer.
Sincerely, Sota",
                "Why was Sota surprised?|Mr. Carter starts work very early.|The bakery was very large.|His class arrived late.|The bread was free.|He starts at 3 a.m.",
                "What did Sota take home?|A roll he made.|A recipe book.|A cake from the shop.|A photo of the oven.|He made his own roll.",
                "What does Sota want to know?|Why Mr. Carter chose his job.|How much the rolls cost.|When the bakery closes.|How to make cake.|He asks how Mr. Carter decided.");
            s.Reading(@"The Story of the Sandwich Bag Forest
Lena, a student in Canada, noticed that her school threw away hundreds of plastic bags every week. She asked her classmates to count the bags for one month. The number was over two thousand. Lena made a poster showing the bags as a 'forest' of plastic trees, and put it in the school entrance. Many students started to bring lunch boxes instead. Some parents also joined by sending food in cloth wraps. After six months, the number of bags was about 70 percent lower. The principal then invited Lena to speak at a city meeting, where two other schools decided to try her idea.",
                "What problem did Lena notice?|Her school threw away many plastic bags.|Students skipped lunch.|The school had no trees.|The entrance was dirty.|First sentence.",
                "What did Lena ask her classmates to do?|Count the bags for a month.|Plant trees.|Buy lunch at school.|Write to the city.|They counted for one month.",
                "What did the poster show?|The bags as a plastic forest.|A real forest in Canada.|A new lunch menu.|Pictures of parents.|A 'forest' of plastic trees.",
                "What happened after six months?|Far fewer bags were thrown away.|The poster was removed.|Lunch boxes were banned.|The school closed its entrance.|About 70 percent lower.",
                "What happened at the city meeting?|Two other schools chose to try the idea.|Lena became principal.|The city banned all plastic.|Parents complained.|Last sentence.");
            s.Dialogue(
                "A: I haven't seen you for a long time.\nB: (   ) How have you been?|It's good to see you again.|I'll see you tomorrow.|Nice to meet you.|I've never seen it.|A greeting between old friends.",
                "A: Could you take a picture of us?\nB: (   ) Which button do I press?|Certainly.|I'm afraid not.|Yes, I took one.|No, you couldn't.|Asking about the button shows agreement.",
                "A: I'm thinking of joining the art club.\nB: (   )|That sounds interesting.|I'm sorry to hear that.|You're welcome.|Here you go.|A positive reaction to a plan.",
                "A: How was the math test?\nB: (   ) I couldn't finish it.|It was really hard.|It was very easy.|It's next Monday.|I love math.|Not finishing suggests difficulty.",
                "A: May I speak to Mr. Sato?\nB: (   ) Would you like to leave a message?|He's out right now.|Speaking.|You have the wrong number.|Here he is.|A message is offered when someone is out.",
                "A: Shall I open the curtains?\nB: (   ) The sun is too bright.|No, please don't.|Yes, please.|Thank you, do it.|That would help.|Brightness is a reason to refuse.",
                "A: What do you think of this jacket?\nB: (   )|It looks good on you.|I think so, too.|It's in the closet.|I bought one yesterday.|Giving an opinion on clothes.",
                "A: When will the next train arrive?\nB: (   )|In about ten minutes.|From platform two.|To Osaka.|Every station.|'When' asks for a time.",
                "A: I failed the audition.\nB: (   ) You can try again next year.|Don't give up.|Well done.|I'm glad to hear it.|No, thanks.|Encouragement after failure.",
                "A: Do you know where the post office is?\nB: (   ) I'm new here, too.|Sorry, I don't.|Sure, follow me.|Yes, it's over there.|Of course I do.|Being new explains not knowing.",
                "A: Would you like something to drink?\nB: (   )|Just water, please.|Yes, I drank it.|I'm cooking now.|Help yourself.|Choosing a drink.",
                "A: Why don't you come with us to the beach?\nB: (   ) I have to look after my brother.|I wish I could.|I'll be there.|Sounds perfect.|Because I like it.|A polite refusal.",
                "A: How about meeting at the library at two?\nB: (   )|That's fine with me.|I'm fine, thank you.|It was two hours.|I borrowed two.|Accepting a suggestion.",
                "A: Thank you for inviting me to dinner.\nB: (   ) Please come in.|I'm glad you could come.|Thank you for the meal.|See you later.|I'd like to go.|A host welcomes a guest.",
                "A: Have you ever tried Indian food?\nB: (   ) But I'd like to.|No, never.|Yes, many times.|I had it yesterday.|Yes, I love it.|Wanting to try implies no experience.");
            return s.Items;
        }

        // =====================================================================
        // PRE-2  (29: 15 vocabulary, 5 dialogue, 2 cloze, 7 reading)
        // =====================================================================
        private static List<EikenQuestion> Pre2()
        {
            var s = new SetBuilder(2501);
            s.Vocab(
                "The new bridge will (   ) the island to the mainland.|connect|complain|compare|consider|'connect A to B'.",
                "Regular exercise has a good (   ) on health.|effect|effort|event|entrance|'have an effect on'.",
                "The concert was so popular that tickets sold (   ) in an hour.|out|off|over|up|'sell out' means none remain.",
                "He (   ) to lend me his car, so I took the bus.|refused|enjoyed|allowed|succeeded|Refusal explains taking the bus.",
                "The company plans to (   ) fifty new workers this spring.|hire|rent|raise|repair|'hire' means employ.",
                "I couldn't (   ) what he said because of the noise.|make out|put off|give up|run into|'make out' means manage to hear.",
                "The museum is free; (   ), you must reserve a time.|however|therefore|for example|in short|Contrast between free and a condition.",
                "Her explanation was so (   ) that everyone understood.|clear|rare|rude|empty|Understanding follows clarity.",
                "Many wild animals are in (   ) of disappearing.|danger|damage|doubt|debt|'in danger of'.",
                "If I (   ) more time, I would learn the violin.|had|have|will have|am having|Second conditional uses the past.",
                "The doctor advised him to (   ) eating salty food.|avoid|achieve|admire|attract|Salty food should be avoided.",
                "This road is (   ) construction until June.|under|in|on|at|'under construction'.",
                "She is not used to (   ) up so early.|getting|get|got|gotten|'be used to' takes -ing.",
                "The price of the tour (   ) lunch and a guide.|includes|depends|belongs|happens|The price covers these.",
                "(   ) of the bad weather, the flight was delayed.|Because|Instead|In spite|Apart|'Because of' gives the cause.");
            s.Dialogue(
                "A: This soup tastes great. What's in it?\nB: (   ) It's my grandmother's secret.|I can't tell you.|I'm not hungry.|Please help yourself.|I'll order it.|A secret cannot be told.",
                "A: I'd like to return these shoes.\nB: Certainly. (   )\nA: Yes, here it is.|Do you have the receipt?|What size would you like?|Would you like a bag?|Are you just looking?|Returns need a receipt.",
                "A: The meeting has been moved to three o'clock.\nB: (   ) I have a dentist appointment then.\nA: Then I'll send you the notes.|I won't be able to make it.|That suits me perfectly.|I'll be there early.|I arranged it myself.|The appointment conflicts.",
                "A: Do you mind if I open the window?\nB: (   ) It's hot in here.|Not at all.|Yes, I do mind.|No, don't.|I'm afraid so.|'Not at all' grants permission.",
                "A: I can't find my wallet anywhere.\nB: (   )\nA: At the cafe, when I paid.|When did you last have it?|How much was it?|Why don't you buy lunch?|Who gave it to you?|The answer gives the last time it was seen.");
            s.Cloze(@"Walking School Buses
In some towns, children go to school on a 'walking school bus.' Adults walk a fixed route, and children join the group at set points along the way. There is no vehicle. Parents like the system because it (  1  ). It also reduces traffic near schools, since fewer families need to drive. However, the plan needs volunteers every morning. (  2  ), some towns ask parents to take turns, so that no one has to walk every day.",
                "Choose the best phrase for (  1  ).|keeps children safe on the way|makes school days shorter|costs more than a real bus|lets children sleep longer|Adults accompany the children.",
                "Choose the best phrase for (  2  ).|To solve this problem|On the other hand|For the same reason|Even before that|It introduces a solution.");
            s.Reading(@"From: Hillside Sports Center
To: Members
Subject: Pool closure
The swimming pool will be closed from May 10 to May 24 for repairs to the heating system. During this time, members may use the pool at Central Gym at no extra cost by showing their membership card. Yoga and dance classes will be held as usual. We will also extend every membership by two weeks, so you do not need to apply for anything.",
                "Why will the pool be closed?|The heating system needs repairs.|The water is being changed.|A contest will be held.|There are too few staff.|Stated in the first sentence.",
                "How can members use the Central Gym pool?|By showing their membership card.|By paying a small fee.|By applying online.|By joining a yoga class.|No extra cost with the card.",
                "What will happen to memberships?|They will be made two weeks longer.|They will become cheaper.|They will need renewal.|They will end on May 24.|Automatic extension.");
            s.Reading(@"Seeds in Storage
Around the world, there are facilities called seed banks. They keep the seeds of crops and wild plants in cold, dry conditions so that the seeds stay alive for many years. This matters because farmers today often grow only a few kinds of each crop. If a new disease attacks one of those kinds, a large part of the harvest could be lost. Seeds saved in banks may carry natural resistance that scientists can use to develop stronger plants.
Keeping seeds is not enough, however. Over time, some lose the ability to grow. Staff therefore test samples regularly. When too few seeds sprout, they plant some, collect fresh seeds, and store those instead. This work takes space, money, and skilled people, and some banks struggle to keep up.",
                "Why are seeds kept cold and dry?|So that they survive for many years.|So that they grow faster.|So that they taste better.|So that they can be sold.|Second sentence.",
                "What risk comes from growing only a few kinds of a crop?|One disease could destroy much of the harvest.|Seeds could become too expensive to store.|Farmers would need more land.|Wild plants would grow too quickly.|Stated in paragraph one.",
                "What do staff do when too few seeds sprout?|Grow plants to get new seeds.|Throw away the whole collection.|Lower the temperature.|Buy seeds from farmers.|They plant some and collect fresh seeds.",
                "What problem do some seed banks have?|They find it hard to keep up with the work.|They have no seeds of wild plants.|They are not allowed to test seeds.|Scientists refuse to use their seeds.|Last sentence.");
            s.Dialogue(
                "A: I'm afraid this seat is taken.\nB: (   ) I didn't know.|Oh, I beg your pardon.|Please take it.|You're quite welcome.|I'm glad to hear that.|Apologizing for the mistake.",
                "A: Would you mind lending me your charger?\nB: (   ) I left it at home.|I wish I could, but I can't.|Not at all, here you are.|Sure, go ahead.|No, I don't mind.|It is not available.",
                "A: This printer isn't working again.\nB: (   )\nA: Yes, but the light is still red.|Have you tried restarting it?|Shall I buy some paper?|Who printed it?|When is it due?|The reply shows something was tried.",
                "A: I'd like to book a table for Friday.\nB: Certainly. (   )\nA: There will be four of us.|How many people will be coming?|What time would you like?|May I have your name?|Would you like to order now?|The answer gives a number.",
                "A: You look exhausted.\nB: (   ) I was writing a report until two.|I hardly slept last night.|I feel wonderful.|I've just had a holiday.|I went to bed early.|Working late means little sleep.",
                "A: How do you like living in the countryside?\nB: (   ) The shops are so far away.|It's a bit inconvenient.|It couldn't be better.|I moved last year.|By bus, mostly.|The distance is a complaint.",
                "A: Excuse me, does this bus stop at the museum?\nB: (   ) You want number 12.|I'm afraid it doesn't.|Yes, it does.|It's closed today.|I've been there twice.|Another bus is suggested.",
                "A: I'm so nervous about tomorrow's presentation.\nB: (   ) You've practiced a lot.|I'm sure you'll do fine.|You should be worried.|It was a great speech.|I'd cancel it.|Reassurance.",
                "A: Could I speak to the manager, please?\nB: (   ) She's in a meeting.|I'm sorry, but she's busy.|Sure, right this way.|This is she.|She has just left for home.|A meeting means she is busy.",
                "A: Shall we share a taxi to the airport?\nB: (   ) It'll be cheaper.|That's a good idea.|I'd rather walk alone.|No, it's too early.|I already paid.|Agreeing with the plan.",
                "A: I can't decide between these two sweaters.\nB: (   )\nA: OK, I'll try them both on.|Why not see how they look on you?|Why don't you go home?|Do you have the receipt?|Are they on the second floor?|The reply agrees to try them on.",
                "A: Do you happen to know when the library closes?\nB: (   ) Let me check the website.|I'm not sure.|At seven, definitely.|It never opens.|I've checked already.|Checking means not knowing yet.",
                "A: I heard you won the speech contest.\nB: (   ) I didn't expect it at all.|Yes, I was really surprised.|No, I didn't enter.|I knew I would.|It's next week.|Surprise matches not expecting it.",
                "A: Can I get you anything else?\nB: (   ) Just the bill, please.|No, that's everything.|Yes, the menu.|Another coffee, please.|I'm still deciding.|Asking for the bill ends the order.",
                "A: Why don't we take a break?\nB: (   ) We've been working for three hours.|I couldn't agree more.|I don't think so.|We just started.|I'm not tired at all.|Long work supports agreeing.");
            return s.Items;
        }

        // =====================================================================
        // PRE-2 PLUS  (31: 17 vocabulary, 6 cloze, 8 reading)
        // =====================================================================
        private static List<EikenQuestion> Pre2Plus()
        {
            var s = new SetBuilder(2601);
            s.Vocab(
                "The city will (   ) a new recycling system next year.|introduce|interrupt|imitate|insult|To introduce a system is to start it.",
                "His (   ) to the team was praised by the coach.|contribution|competition|condition|confusion|'contribution to'.",
                "The event was (   ) until next month because of snow.|postponed|preserved|predicted|persuaded|'postpone' means delay.",
                "She has a strong (   ) to learn about other cultures.|desire|distance|disease|degree|'a desire to do'.",
                "The two plans differ (   ) in cost.|considerably|consciously|carelessly|cheerfully|Modifies the size of a difference.",
                "We need to (   ) with a better idea by Friday.|come up|get along|look after|turn down|'come up with' means think of.",
                "The factory had to (   ) production when demand fell.|reduce|require|reflect|recover|Low demand leads to cuts.",
                "Volunteers are (   ) to wear long sleeves in the forest.|encouraged|estimated|exported|exchanged|'be encouraged to do'.",
                "The instructions were (   ), so I had to read them again.|confusing|confused|confuse|confusion|-ing describes what causes confusion.",
                "Sales have increased (   ) since the shop began online orders.|steadily|nervously|politely|secretly|Describes a trend.",
                "I wish I (   ) harder when I was a student.|had studied|have studied|study|would study|A past regret takes the past perfect.",
                "The new law will (   ) effect in April.|take|make|do|give|'take effect' means begin to apply.",
                "Not only the students but also the teacher (   ) surprised.|was|were|have|being|The verb agrees with the nearer subject.",
                "He kept his (   ) and helped me move on Saturday.|promise|profit|pressure|privacy|'keep a promise'.",
                "The research team (   ) out a survey of 2,000 people.|carried|brought|held|let|'carry out' means conduct.",
                "Without your advice, I (   ) the mistake.|would have made|will make|make|had made|Unreal past condition.",
                "Local people were (   ) to the plan to build a highway.|opposed|objected|refused|denied|'be opposed to'.");
            s.Cloze(@"Libraries of Things
Some communities run 'libraries of things,' where members borrow tools, tents, or kitchen machines instead of books. Many of these items are used only a few times a year, so buying them (  1  ). Borrowing also means that fewer products need to be made. Running such a library is not easy, though. Items break, and someone has to check and repair them. (  2  ), many libraries charge a small yearly fee. Some also hold workshops where members (  3  ).",
                "Choose the best phrase for (  1  ).|is often a waste of money|is usually required by law|helps them last longer|is the cheapest choice|Rarely used items are poor purchases.",
                "Choose the best phrase for (  2  ).|To cover these costs|In contrast to this|Despite such income|As a surprising result|The fee pays for repairs.",
                "Choose the best phrase for (  3  ).|learn how to fix things themselves|sell their old books|compete to buy new tools|pay to have others shop for them|Workshops relate to skills and repair.");
            s.Cloze(@"Sleep and Memory
Many students stay up late before a test. Scientists, however, say that this may (  4  ). While we sleep, the brain organizes information learned during the day. In a number of experiments, people who slept after studying remembered more than those who stayed awake. (  5  ), short naps have also been found to help. This does not mean sleep replaces study. A person must first learn something in order to (  6  ).",
                "Choose the best phrase for (  4  ).|do more harm than good|be the best strategy|improve their scores|save their energy|The passage argues against staying up.",
                "Choose the best phrase for (  5  ).|In addition|Otherwise|Nevertheless|In other words|It adds another finding.",
                "Choose the best phrase for (  6  ).|remember it later|fall asleep quickly|forget it completely|avoid taking the test|Sleep strengthens what was learned.");
            s.Reading(@"From: Naomi Reed, Event Office
To: All food stall owners
Subject: Autumn Festival changes
This year the festival will move from the station square to Lakeside Park, because road work will still be going on near the station. Each stall will have access to electricity, but the supply is limited, so please tell us by September 5 which machines you plan to use. We are also asking all stalls to stop using plastic containers. The office has arranged a discount with a company that sells paper ones; the order form is attached.",
                "Why is the festival moving?|There will be road work near the station.|The park costs less to rent.|The square was too small.|Stall owners asked for it.|Stated in the first sentence.",
                "What must owners report by September 5?|The machines they intend to use.|The number of staff they have.|The prices of their food.|The containers they sold last year.|Because power is limited.",
                "What has the office done about containers?|Arranged a discount on paper ones.|Ordered free plastic ones.|Banned all takeout food.|Hired a company to wash them.|See the last sentence.");
            s.Reading(@"Bringing Back the Night
For most of history, the night sky was full of stars. Today, artificial light hides them from many city residents. Light pollution is not only a problem for astronomers. Baby sea turtles, which find the ocean by its faint brightness, may crawl toward street lamps instead. Some migrating birds become confused by lit towers.
Unlike many kinds of pollution, this one can be reduced almost immediately. Covers that direct light downward, dimmer bulbs, and timers all help. Some towns have adopted such measures and found that their electricity bills fell as well. Still, residents sometimes worry that darker streets will invite crime. Studies on this question have produced mixed results, so planners often make changes gradually and ask for local opinions. The aim is not to remove light but to put it only where and when it is needed.",
                "What is said about light pollution?|It affects animals as well as astronomers.|It is only a problem in the countryside.|It was common throughout history.|It helps birds find their way.|Turtles and birds are examples.",
                "Why might baby turtles go the wrong way?|Lamps can look brighter than the ocean.|Towers block the beach.|The sand becomes too warm.|Timers make loud noises.|They follow brightness.",
                "What extra benefit have some towns seen?|Lower electricity bills.|Less traffic.|More tourists.|Cleaner beaches.|Paragraph two.",
                "Why do planners often change lighting gradually?|The effect on crime is unclear and residents have concerns.|New bulbs take years to produce.|Astronomers oppose sudden changes.|The law forbids timers.|Studies are mixed, so they seek opinions.",
                "Which best states the aim described?|To use light only where and when needed.|To turn off all lights at night.|To replace street lamps with towers.|To move residents out of cities.|Last sentence.");
            s.Dialogue(
                "A: I'm thinking of getting a part-time job.\nB: (   )|Where are you planning to apply?|When did you quit?|How was your salary last year?|Who fired you?|'Where are you planning to apply?' is the natural reply.",
                "A: Would it be all right if I handed this in tomorrow?\nB: (   )|I'm afraid the deadline is today.|Yes, I handed it in.|You're welcome to it.|No, it was yesterday's news.|'I'm afraid the deadline is today.' is the natural reply.",
                "A: My laptop suddenly stopped working.\nB: (   )|Did you save your files somewhere else?|Shall I buy you a desk?|Was the movie any good?|How long is your vacation?|'Did you save your files somewhere else?' is the natural reply.",
                "A: I'd like to exchange this shirt for a larger one.\nB: (   )|Let me check if we have it in stock.|That will be all, thank you.|I'm glad it fits so well.|You can pay me back later.|'Let me check if we have it in stock.' is the natural reply.",
                "A: How did your interview go?\nB: (   )|Better than I expected.|By train, as usual.|At the main office.|Twice a month.|'Better than I expected.' is the natural reply.",
                "A: I'm sorry to have kept you waiting.\nB: (   )|Don't worry, I just got here.|Yes, you should be going.|I'll keep it for you.|It was nice waiting on you.|'Don't worry, I just got here.' is the natural reply.",
                "A: Could you fill me in on what I missed?\nB: (   )|Sure, we mainly discussed the budget.|Sure, I'll fill the glass.|No, I didn't miss you.|The form is already full.|'Sure, we mainly discussed the budget.' is the natural reply.",
                "A: I can't get this assignment done by myself.\nB: (   )|Why don't we work on it together?|Then you must be finished.|I'm glad it was so easy.|Who gave you the prize?|'Why don't we work on it together?' is the natural reply.",
                "A: Do you have any plans for the long weekend?\nB: (   )|Nothing in particular.|It was three days.|I planned it last year.|No, it isn't long.|'Nothing in particular.' is the natural reply.",
                "A: This restaurant is fully booked tonight.\nB: (   )|Let's try somewhere else, then.|Great, let's sit by the window.|I'll have the same, please.|Then we arrived too late yesterday.|'Let's try somewhere else, then.' is the natural reply.",
                "A: You've been coughing all morning.\nB: (   )|I think I'm coming down with something.|I've never felt better.|I coughed it up to you.|The morning was lovely.|'I think I'm coming down with something.' is the natural reply.",
                "A: Is there anything I can do to help with the party?\nB: (   )|Could you pick up some drinks?|I had a wonderful time.|It helped me a lot.|The party was canceled by you, wasn't it?|'Could you pick up some drinks?' is the natural reply.",
                "A: I ended up spending far more than I meant to.\nB: (   )|What did you buy?|How much did you save?|Why didn't you go shopping?|When will you earn it?|'What did you buy?' is the natural reply.",
                "A: Would you mind if I borrowed your notes?\nB: (   )|Not at all, here you are.|Yes, please take them.|I borrowed them too.|No, I would mind nothing you said.|'Not at all, here you are.' is the natural reply.",
                "A: The train has been delayed by an hour.\nB: (   )|We might as well get some coffee.|Then we'd better run.|I'm glad it left early.|So we've missed nothing but the bus.|'We might as well get some coffee.' is the natural reply.",
                "A: I've decided to study abroad next year.\nB: (   )|What made you decide that?|How was your stay?|When did you come back?|Did you enjoy being there?|'What made you decide that?' is the natural reply.",
                "A: I wonder if you could speak a little more slowly.\nB: (   )|Of course, I'm sorry about that.|Yes, I wonder too.|I spoke to her slowly.|No, you're not slow.|'Of course, I'm sorry about that.' is the natural reply.",
                "A: Our team lost again yesterday.\nB: (   )|That's a shame. Better luck next time.|Congratulations on the victory!|I'm so happy for you.|You must be thrilled.|'That's a shame. Better luck next time.' is the natural reply.",
                "A: Have you got a minute?\nB: (   )|Sure, what's up?|Yes, it's two o'clock.|I got it last week.|No, I've got an hour hand.|'Sure, what's up?' is the natural reply.",
                "A: I'm not sure which course to take.\nB: (   )|Have you talked to your adviser?|Did you pass the course?|Which teacher did you become?|How long have you graduated?|'Have you talked to your adviser?' is the natural reply.");
            s.Grammar(
                "If I were you, I (   ) a doctor.|would see|will see|saw|have seen|Correct sentence: If I were you, I would see a doctor.",
                "The bridge (   ) next year.|will be built|will build|is building by|has built|Correct sentence: The bridge will be built next year.",
                "I've been waiting here (   ) over an hour.|for|since|during|from|Correct sentence: I've been waiting here for over an hour.",
                "This is the town (   ) I was born.|where|which|what|whose|Correct sentence: This is the town where I was born.",
                "She asked me (   ) I could help her.|whether|that|what|which|Correct sentence: She asked me whether I could help her.",
                "He is too young (   ) a car.|to drive|driving|that drives|for drive|Correct sentence: He is too young to drive a car.",
                "By the time we arrived, the movie (   ).|had started|has started|starts|will start|Correct sentence: By the time we arrived, the movie had started.",
                "I'm looking forward to (   ) from you.|hearing|hear|heard|be heard|Correct sentence: I'm looking forward to hearing from you.",
                "The news made her (   ) happy.|feel|to feel|felt|feeling|Correct sentence: The news made her feel happy.",
                "(   ) tired, he went to bed early.|Feeling|Felt|To be felt|Feels|Correct sentence: Feeling tired, he went to bed early.",
                "You had better (   ) out in this storm.|not go|not to go|don't go|not going|Correct sentence: You had better not go out in this storm.",
                "This camera is not as expensive (   ) that one.|as|than|so|like|Correct sentence: This camera is not as expensive as that one.",
                "The man (   ) car was stolen called the police.|whose|who|whom|which|Correct sentence: The man whose car was stolen called the police.",
                "I regret (   ) him the secret. Now everyone knows.|telling|to tell|tell|to telling|Correct sentence: I regret telling him the secret. Now everyone knows.",
                "Neither of the answers (   ) correct.|is|be|being|to be|Correct sentence: Neither of the answers is correct.",
                "He suggested (   ) a different route.|taking|to take|take|taken|Correct sentence: He suggested taking a different route.",
                "I'll call you as soon as I (   ) home.|get|will get|got|would get|Correct sentence: I'll call you as soon as I get home.",
                "The more expensive hotel was by (   ) the better one.|far|very|so|too|Correct sentence: The more expensive hotel was by far the better one.",
                "It was so hot (   ) we stayed indoors.|that|as|to|which|Correct sentence: It was so hot that we stayed indoors.",
                "(   ) you like it or not, we have to leave.|Whether|If|Unless|Either|Correct sentence: Whether you like it or not, we have to leave.");
            return s.Items;
        }

        // =====================================================================
        // GRADE 2  (31: 17 vocabulary, 6 cloze, 8 reading)
        // =====================================================================
        private static List<EikenQuestion> Grade2()
        {
            var s = new SetBuilder(2001);
            s.Vocab(
                "The scientist's theory was later (   ) by new evidence.|confirmed|confined|consumed|conquered|Evidence confirms a theory.",
                "The company offers a flexible work (   ) to its employees.|schedule|surface|symptom|scenery|'work schedule'.",
                "Smoking is strictly (   ) in all areas of the hospital.|prohibited|promoted|provided|proposed|Hospitals forbid smoking.",
                "He was (   ) enough to admit that he had been wrong.|honest|vacant|fragile|artificial|Admitting error shows honesty.",
                "The government is trying to (   ) the problem of food waste.|tackle|trace|tempt|tremble|'tackle a problem'.",
                "Prices vary (   ) on the season.|depending|relying|hanging|resting|'depending on'.",
                "The two companies reached an (   ) after months of talks.|agreement|amusement|appetite|ambulance|'reach an agreement'.",
                "Her illness (   ) her from attending the ceremony.|prevented|avoided|denied|refused|'prevent A from -ing'.",
                "The new material is (   ) light but very strong.|extremely|barely|formerly|mutually|Intensifies 'light'.",
                "I'll (   ) over the documents before the meeting.|look|make|put|keep|'look over' means review.",
                "The old factory was (   ) into an art gallery.|converted|consulted|contacted|contained|'convert into'.",
                "(   ) the rain, thousands of people joined the march.|Despite|Although|However|Because|'Despite' precedes a noun.",
                "The more you practice, (   ) you will become.|the more skillful|more skillful|the most skillful|skillful|'the more ..., the more ...'.",
                "It's high time we (   ) something about this.|did|will do|have done|to do|'It's high time' takes the past.",
                "She had her bicycle (   ) yesterday.|repaired|repair|repairing|to repair|'have something done'.",
                "The plan sounds good in (   ), but it may not work.|theory|fact|advance|return|'in theory'.",
                "Demand for the product far (   ) supply last winter.|exceeded|expanded|extended|exposed|'exceed' means be greater than.");
            s.Cloze(@"Cool Roofs
In summer, dark roofs absorb sunlight and pass the heat into buildings. One simple response is to cover roofs with light-colored paint. Because pale surfaces reflect more sunlight, rooms below them (  1  ). This can reduce the need for air conditioning. The method is not suitable everywhere, however. In cold regions, buildings benefit from the sun's warmth in winter, so a white roof could (  2  ). Builders therefore need to (  3  ) before choosing it.",
                "Choose the best phrase for (  1  ).|stay cooler|grow darker|need more heating in summer|become larger|Less heat is absorbed.",
                "Choose the best phrase for (  2  ).|increase heating costs|lower winter fuel use|make summers colder elsewhere|remove the need for windows|Lost warmth must be replaced.",
                "Choose the best phrase for (  3  ).|consider the local climate|ignore winter temperatures|paint every building|raise the price of paint|Suitability depends on region.");
            s.Cloze(@"Learning by Teaching
Students are often told that explaining a subject to others helps them learn it. Research tends to support this idea. When people prepare to teach, they must arrange facts in a logical order, and in doing so they often (  4  ). Questions from listeners push them further. (  5  ), the benefit is smaller when the speaker simply reads notes aloud. What matters is that the teacher (  6  ).",
                "Choose the best phrase for (  4  ).|notice gaps in their own understanding|lose interest in the topic|memorize less than before|avoid difficult points entirely|Organizing reveals what one does not know.",
                "Choose the best phrase for (  5  ).|On the other hand|For this reason|Likewise|As a result|It contrasts with the benefit described.",
                "Choose the best phrase for (  6  ).|actively reorganizes the material|speaks as quickly as possible|uses the textbook's exact words|has a large audience|Active processing is the key.");
            s.Reading(@"From: Daniel Ortiz
To: Customer Support, BrightHome
Subject: Order 4471
I ordered a desk lamp on March 2, and it arrived yesterday. Unfortunately, the base is cracked, although the box showed no damage. I have attached two photos. I would prefer a replacement to a refund, but I need the lamp before March 20, when I begin working from home. If a replacement cannot reach me by then, please return my money so that I can buy one locally.",
                "What is wrong with the lamp?|Its base is cracked.|It is the wrong color.|It does not fit the desk.|Its bulb is missing.|Second sentence.",
                "What does Daniel say about the box?|It did not appear damaged.|It arrived open.|It was thrown away unopened.|It was the wrong size.|No damage was visible.",
                "When would Daniel want a refund?|If a new lamp cannot arrive by March 20.|If the photos are rejected.|If the replacement costs more.|If he stops working from home.|Last sentence.");
            s.Reading(@"Repair Instead of Replace
When a phone or washing machine breaks, many people buy a new one. Often this is because repair is difficult: parts are unavailable, manuals are not published, or products are glued shut. A movement known as 'right to repair' argues that owners and independent shops should have access to the parts and information needed to fix what they have bought.
Supporters say this would save consumers money and cut electronic waste. Some manufacturers have expressed concern, warning that poorly performed repairs could be unsafe and that designs might be copied. In response, several governments have introduced rules requiring makers of certain appliances to supply spare parts for a number of years.
Laws alone may not change habits. If a repair costs nearly as much as a new item, many customers will still choose the latter. For repair to become common, it must be affordable and convenient, not merely possible.",
                "According to the passage, why is repair often difficult?|Parts and repair information may be unavailable.|Most owners refuse to learn.|New items are never sold.|Governments ban independent shops.|Paragraph one.",
                "What do supporters claim?|It would save money and reduce waste.|It would make products safer to copy.|It would raise the price of parts.|It would end the need for shops.|Paragraph two.",
                "What concern have some manufacturers raised?|Bad repairs could be dangerous.|Parts would last too long.|Customers would buy too many items.|Manuals would be too short.|Safety and copying.",
                "What have several governments done?|Required some makers to supply spare parts.|Banned glue in all products.|Paid for every repair.|Stopped imports of appliances.|Paragraph two.",
                "What is the author's main point in the last paragraph?|Repair must also be cheap and easy to become common.|Laws have already changed most people's habits.|New items are always the better choice.|Repair is impossible for most products.|Final sentence.");
            s.Dialogue(
                "A: I'm having second thoughts about moving to Osaka.\nB: (   )|What's making you hesitate?|When did you arrive there?|How do you like your new home?|Why did you move back?|'What's making you hesitate?' is the natural reply.",
                "A: Could you cover my shift on Friday?\nB: (   )|I wish I could, but I have an exam.|Yes, it's covered with a cloth.|Sure, I'll shift the table.|No, Friday covers me.|'I wish I could, but I have an exam.' is the natural reply.",
                "A: The meeting dragged on for three hours.\nB: (   )|No wonder you look worn out.|That must have been refreshingly short.|I'm glad you skipped it.|Then it hasn't started yet.|'No wonder you look worn out.' is the natural reply.",
                "A: I'm afraid we've run out of the lunch special.\nB: (   )|In that case, what do you recommend?|Great, I'll have two of them.|How long have you been running?|Then I'll pay for it now.|'In that case, what do you recommend?' is the natural reply.",
                "A: You're really getting the hang of this software.\nB: (   )|Thanks, but I still have a lot to learn.|Yes, I'll hang it on the wall.|No, I got it for free.|I'm sorry for breaking it.|'Thanks, but I still have a lot to learn.' is the natural reply.",
                "A: I can't make up my mind between the two offers.\nB: (   )|What matters most to you in a job?|When did you turn them both down?|Why did they reject you?|Did you make up with them?|'What matters most to you in a job?' is the natural reply.",
                "A: Would you care to join us for dinner?\nB: (   )|I'd love to, but I've already eaten.|I don't care who joins.|Yes, I took care of it.|Dinner was joined yesterday.|'I'd love to, but I've already eaten.' is the natural reply.",
                "A: I've been trying to reach the landlord all week.\nB: (   )|Have you tried sending an email?|Is he tall enough to reach it?|So you spoke with him daily?|Why did you move his ladder?|'Have you tried sending an email?' is the natural reply.",
                "A: The repairs will cost more than we estimated.\nB: (   )|Can we put some of them off?|Good, we'll save money.|Then let's estimate the past.|I'm glad it's so cheap.|'Can we put some of them off?' is the natural reply.",
                "A: Sorry, I didn't catch your name.\nB: (   )|It's Hayashi. H-A-Y-A-S-H-I.|I caught it yesterday.|No, you can't have it.|You're welcome to catch up.|'It's Hayashi. H-A-Y-A-S-H-I.' is the natural reply.",
                "A: I hear the company is cutting back on travel.\nB: (   )|So we'll be meeting online more often.|Great, more business trips for us.|I'll book three flights at once.|Then travel budgets must have doubled.|'So we'll be meeting online more often.' is the natural reply.",
                "A: Do you think it'll clear up by this afternoon?\nB: (   )|I doubt it. Look at those clouds.|Yes, I cleared the table.|I cleared it up with him.|No, I think it was sunny.|'I doubt it. Look at those clouds.' is the natural reply.",
                "A: I ought to have backed up those photos.\nB: (   )|Maybe a technician can recover them.|Good thing you lost nothing.|Yes, you should delete them now.|Then please back away.|'Maybe a technician can recover them.' is the natural reply.",
                "A: How are you finding your new job?\nB: (   )|It's demanding, but rewarding.|I found it on a website.|I'm still looking for the office key.|By the second station.|'It's demanding, but rewarding.' is the natural reply.",
                "A: I don't suppose you have a spare umbrella.\nB: (   )|As a matter of fact, I do.|Yes, I suppose you don't.|No, I spared it.|The weather supposes so.|'As a matter of fact, I do.' is the natural reply.",
                "A: This gym membership isn't worth it anymore.\nB: (   )|You could always cancel it.|Then you should pay double.|I'm glad you use it daily.|When will you join it?|'You could always cancel it.' is the natural reply.",
                "A: Let's call it a day.\nB: (   )|Good idea. We can finish tomorrow.|I'd call it Tuesday.|Who did you call?|Fine, let's start a new project now.|'Good idea. We can finish tomorrow.' is the natural reply.",
                "A: I'm sorry, but the manager is unavailable.\nB: (   )|When would be a good time to call back?|Great, put me through now.|I'm not available either way you look.|Then I'll manage her.|'When would be a good time to call back?' is the natural reply.",
                "A: Why the long face?\nB: (   )|My application was turned down.|I've always had this haircut.|It's a long way from here.|I won first prize.|'My application was turned down.' is the natural reply.",
                "A: I could use a hand with this sofa.\nB: (   )|Where would you like it moved?|You can use mine for writing.|I handed it in already.|Sofas don't need to be used.|'Where would you like it moved?' is the natural reply.");
            s.Grammar(
                "If she had left earlier, she (   ) the train.|would have caught|would catch|will have caught|had caught|Correct sentence: If she had left earlier, she would have caught the train.",
                "I'd rather you (   ) smoke in here.|didn't|don't|won't|not|Correct sentence: I'd rather you didn't smoke in here.",
                "(   ) from the plane, the city looked tiny.|Seen|Seeing|To see|Having seeing|Correct sentence: Seen from the plane, the city looked tiny.",
                "He talks as if he (   ) everything.|knew|know|will know|has knew|Correct sentence: He talks as if he knew everything.",
                "The report must (   ) by Friday.|be submitted|submit|be submitting|have submit|Correct sentence: The report must be submitted by Friday.",
                "No sooner had I sat down (   ) the phone rang.|than|when|then|before|Correct sentence: No sooner had I sat down than the phone rang.",
                "This is the very thing (   ) I was looking for.|that|what|where|whose|Correct sentence: This is the very thing that I was looking for.",
                "I had my wallet (   ) on the train.|stolen|steal|stealing|to steal|Correct sentence: I had my wallet stolen on the train.",
                "(   ) hard he tried, he could not open it.|However|Whatever|Although|Despite|Correct sentence: However hard he tried, he could not open it.",
                "She is said (   ) in Paris as a child.|to have lived|to living|that she lived|having lived to|Correct sentence: She is said to have lived in Paris as a child.",
                "You should have (   ) me the truth.|told|tell|telling|to tell|Correct sentence: You should have told me the truth.",
                "Not until I got home (   ) my mistake.|did I notice|I noticed|I did notice|noticed I|Correct sentence: Not until I got home did I notice my mistake.",
                "The museum, (   ) was built in 1920, is closing.|which|that|where|what|Correct sentence: The museum, which was built in 1920, is closing.",
                "(   ) it not for your help, I would be lost.|Were|Was|Had|If|Correct sentence: Were it not for your help, I would be lost.",
                "He left the door (   ) all night.|unlocked|unlocking|unlock|to unlock|Correct sentence: He left the door unlocked all night.",
                "The number of visitors (   ) increasing.|is|are|have|were|Correct sentence: The number of visitors is increasing.",
                "I can't help (   ) about the results.|worrying|to worry|worry|worried|Correct sentence: I can't help worrying about the results.",
                "We'll go ahead (   ) it rains heavily.|unless|without|except|despite|Correct sentence: We'll go ahead unless it rains heavily.",
                "She speaks English, to say (   ) of French.|nothing|anything|none|no|Correct sentence: She speaks English, to say nothing of French.",
                "(   ) he said surprised everyone.|What|That|Which|Who|Correct sentence: What he said surprised everyone.");
            return s.Items;
        }

        // =====================================================================
        // PRE-1  (31: 18 vocabulary, 6 cloze, 7 reading)
        // =====================================================================
        private static List<EikenQuestion> Pre1()
        {
            var s = new SetBuilder(1501);
            s.Vocab(
                "The committee's (   ) report ran to 900 pages and left no detail out.|exhaustive|evasive|elusive|erratic|'exhaustive' means covering everything.",
                "The minister gave an (   ) answer, avoiding any clear commitment.|evasive|explicit|emphatic|earnest|Avoiding commitment is evasive.",
                "Heavy rain (   ) the damage caused by the earthquake.|compounded|commended|compiled|complied|'compound' means make worse.",
                "The company tried to (   ) its losses by selling property.|offset|outlast|overhear|uphold|'offset' means counterbalance.",
                "His claims were (   ) by a lack of supporting data.|undermined|underlined|underwritten|undertaken|Lack of data weakens claims.",
                "The new drug may (   ) the symptoms but does not cure the disease.|alleviate|allocate|allege|alienate|'alleviate' means ease.",
                "Officials warned of an (   ) shortage of nurses.|acute|agile|ample|aloof|'acute shortage' means severe.",
                "The two accounts of the incident are difficult to (   ).|reconcile|recollect|recruit|redeem|To reconcile is to make consistent.",
                "The museum's (   ) includes over 30,000 prints.|collection|compulsion|concession|conviction|Prints form a collection.",
                "After years of (   ), the family finally paid off its debts.|frugality|hostility|futility|brevity|Thrift allows repayment.",
                "The speaker's tone was so (   ) that the audience felt talked down to.|condescending|compassionate|candid|cordial|Talking down is condescension.",
                "The rules are applied in a rather (   ) fashion, with no clear logic.|arbitrary|meticulous|coherent|impartial|No logic means arbitrary.",
                "The charity relies heavily on private (   ).|donors|debtors|deputies|dwellers|Charities rely on donors.",
                "Engineers must (   ) the risk of flooding before approving the site.|assess|assert|assent|assail|'assess' means evaluate.",
                "The witness later (   ) her statement, saying it was false.|retracted|reinforced|reiterated|retained|To retract is to withdraw.",
                "The candidate tried to (   ) himself from the scandal.|distance|dispose|dissolve|distill|'distance oneself from'.",
                "The negotiations (   ) down over the issue of funding.|broke|fell|wore|cut|'break down' means fail.",
                "Few people could have foreseen how the trend would (   ) out.|play|hold|wear|single|'play out' means develop.");
            s.Cloze(@"The Trouble with Averages
Public services are often designed around the 'average' user. The approach seems sensible, since planners cannot tailor every seat or form to each individual. Yet an average is a statistical summary, and it is possible that (  1  ). Studies of body measurements, for instance, have shown that very few people are close to average on several dimensions at once. Equipment built for that imaginary figure therefore (  2  ). A more promising principle is to design for a range, through adjustable features. Such features raise initial costs, but they (  3  ).",
                "Choose the best phrase for (  1  ).|no actual person matches it closely|everyone falls exactly on it|it can never be calculated|planners have ignored it for years|The next sentence shows this.",
                "Choose the best phrase for (  2  ).|may suit almost no one well|tends to fit the majority perfectly|becomes cheaper to repair|is rejected by statisticians|Designing for a nonexistent person fails many.",
                "Choose the best phrase for (  3  ).|can spare organizations later expense|rarely benefit the people using them|force users to conform to one size|make measurement unnecessary for good|'but' signals a compensating advantage.");
            s.Cloze(@"Quiet Recoveries
When a species returns from the edge of extinction, the news is usually celebrated. Recovery, however, can (  4  ). Where large grazing animals or predators have been absent for generations, farmers have adapted to their absence, and the animals' reappearance may bring real losses. Conservationists who dismiss these complaints risk (  5  ). Programs that compensate farmers, or involve them in monitoring, have often met less resistance. The lesson is that protecting wildlife (  6  ).",
                "Choose the best phrase for (  4  ).|create new sources of conflict|happen without any human effort|end all need for protection|reduce public interest in farming|The next sentence describes conflict.",
                "Choose the best phrase for (  5  ).|losing the support their work depends on|saving too many animals too quickly|overpaying for farmland|being praised by rural residents|Dismissing locals alienates them.",
                "Choose the best phrase for (  6  ).|is as much a social task as a biological one|should be left entirely to farmers|is impossible once a species declines|matters less than raising crop yields|The examples stress human relations.");
            s.Reading(@"The Return of the Night Train
Overnight rail services, widely abandoned in Europe as budget airlines expanded, have attracted renewed attention. Advocates point out that a sleeper train can replace both a flight and a hotel night while producing far lower emissions. Several operators have announced new routes.
The revival faces obstacles that enthusiasm cannot remove. Sleeping cars carry fewer passengers than daytime coaches and can often make only one journey per day, so each ticket must cover a large share of costs. Cross-border services must also cope with differing signaling systems and track fees. Unless policymakers address these structural disadvantages, for example by reconsidering how fuel and track use are charged, night trains are likely to remain a niche product.",
                "Why had many night trains been withdrawn?|Low-cost airlines had grown.|Their emissions were too high.|Hotels had lobbied against them.|Signaling had become identical.|First sentence.",
                "Why is it hard for night trains to make money?|They carry relatively few people and run few trips.|Passengers refuse to pay for beds.|They use more fuel than aircraft.|Daytime coaches are banned on the same track.|Low capacity and utilization.",
                "What is the author's view?|Policy changes are needed for wider success.|Public enthusiasm guarantees success.|The revival should be abandoned.|Airlines will soon run the trains.|Final sentence.");
            s.Reading(@"Who Owns a Discovery?
Citizen science projects invite members of the public to count birds, classify galaxies, or report rainfall. The resulting datasets can be far larger than any research team could assemble alone. Early skepticism centered on accuracy, but careful design, such as asking several volunteers to judge the same item, has shown that reliable results are achievable.
A subtler question concerns credit. Volunteers typically agree to donate their observations, and many are content to do so. Yet when a finding leads to a prominent publication, contributors may be acknowledged only as an anonymous crowd. Some projects now name participants as co-authors or consult them about research goals. Critics argue that authorship implies responsibility for conclusions that volunteers cannot reasonably accept. Defenders reply that there are intermediate forms of recognition, and that people who feel like partners rather than instruments are more likely to stay.",
                "What early doubt about citizen science is mentioned?|Whether the data would be accurate.|Whether anyone would volunteer.|Whether datasets would be too small to store.|Whether galaxies could be photographed.|Paragraph one.",
                "How can projects improve reliability?|By having several people judge the same item.|By limiting volunteers to experts.|By publishing results before checking them.|By collecting fewer observations.|Given as an example of design.",
                "What objection do critics raise to co-authorship?|Authors must answer for conclusions volunteers cannot vouch for.|Volunteers would demand large salaries.|Journals cannot print long lists.|It would make datasets less accurate.|Authorship implies responsibility.",
                "What do defenders suggest?|Recognition can take forms short of full authorship.|Volunteers should not be told the research goals.|Anonymity is the only fair option.|Participants are best treated as instruments.|Last sentence.");
            s.Dialogue(
                "A: I'm swamped with work this week.\nB: (   )|Is there anything I can take off your plate?|Lucky you, having so much free time.|You should have dried off first.|Shall I give you even more, then?|'Is there anything I can take off your plate?' is the natural reply.",
                "A: The board has shelved our proposal.\nB: (   )|Did they say whether they'd revisit it?|Fantastic, when do we start?|Which shelf did they approve?|So it passed unanimously?|'Did they say whether they'd revisit it?' is the natural reply.",
                "A: I'm not sold on the new schedule.\nB: (   )|What are your reservations about it?|How much did you pay for it?|Then you must love it.|Who did you sell it to?|'What are your reservations about it?' is the natural reply.",
                "A: We may have to agree to disagree.\nB: (   )|Fair enough. Let's leave it there.|Great, so you accept my view entirely.|I never agreed to that meeting.|Then we have no difference at all.|'Fair enough. Let's leave it there.' is the natural reply.",
                "A: That vendor has let us down again.\nB: (   )|Perhaps it's time we looked elsewhere.|We should reward them with more orders.|I'm delighted they're so reliable.|How kind of them to deliver early.|'Perhaps it's time we looked elsewhere.' is the natural reply.",
                "A: I took the figures at face value.\nB: (   )|Didn't you check the underlying data?|So you audited every line?|Were their faces that expensive?|Good, you were suitably skeptical.|'Didn't you check the underlying data?' is the natural reply.",
                "A: Could you run that by me once more?\nB: (   )|Sure. Which part was unclear?|No, I don't jog.|I ran by your house.|Yes, I'll run the company.|'Sure. Which part was unclear?' is the natural reply.",
                "A: I'm afraid I spoke out of turn earlier.\nB: (   )|No harm done. It needed saying.|Yes, you turned very quietly.|Then please wait for your bus.|Good, you never said a word.|'No harm done. It needed saying.' is the natural reply.",
                "A: The deadline has been brought forward.\nB: (   )|We'd better get a move on, then.|Wonderful, we can relax.|I'll push my chair back.|So we have an extra month.|'We'd better get a move on, then.' is the natural reply.",
                "A: He's been beating around the bush all morning.\nB: (   )|Just ask him to get to the point.|I didn't know he was a gardener.|Yes, he was admirably direct.|Then call the police at once.|'Just ask him to get to the point.' is the natural reply.",
                "A: Our funding application was rejected on a technicality.\nB: (   )|Is there any way to appeal?|Congratulations, you must be pleased.|So the science was their only concern?|How much will you receive?|'Is there any way to appeal?' is the natural reply.",
                "A: I wouldn't read too much into her silence.\nB: (   )|You're right. She may just be busy.|Yes, her letter was very long.|I can't read without glasses either.|So she told you everything.|'You're right. She may just be busy.' is the natural reply.",
                "A: The renovation is turning into a money pit.\nB: (   )|Should we scale back the plans?|Great, the returns are pouring in.|Let's dig another one in the garden.|So we're well under budget.|'Should we scale back the plans?' is the natural reply.",
                "A: I'm on the fence about accepting the transfer.\nB: (   )|What would tip the balance?|Please climb down carefully.|Congratulations on refusing outright.|So your mind is made up.|'What would tip the balance?' is the natural reply.",
                "A: The new intern really hit the ground running.\nB: (   )|Yes, she needed hardly any training.|Oh no, is she badly hurt?|Yes, she's been very slow to adapt.|I'll tell her to stop jogging indoors.|'Yes, she needed hardly any training.' is the natural reply.",
                "A: Would it be out of line to ask about salary?\nB: (   )|Not at this stage of the process.|The line has been busy all day.|Yes, I asked for a straight line.|Salaries are never paid in lines.|'Not at this stage of the process.' is the natural reply.",
                "A: We can't keep papering over these problems.\nB: (   )|Agreed. We need to address the root cause.|Yes, let's buy more wallpaper.|Good, ignoring them has worked so well.|The printer is out of paper too.|'Agreed. We need to address the root cause.' is the natural reply.",
                "A: I've had it up to here with the delays.\nB: (   )|I understand. It's been frustrating for everyone.|I'm glad you're enjoying them.|How tall are you, exactly?|So you'd like a few more?|'I understand. It's been frustrating for everyone.' is the natural reply.",
                "A: Don't count your chickens just yet.\nB: (   )|True, nothing has been signed.|I only have two, so it's easy.|Yes, the deal is completely final.|I didn't know you kept a farm.|'True, nothing has been signed.' is the natural reply.",
                "A: I hate to be the bearer of bad news.\nB: (   )|Go ahead. I'd rather know now.|Congratulations, that's wonderful.|Please bear with the good news.|I'm not fond of bears either.|'Go ahead. I'd rather know now.' is the natural reply.");
            s.Grammar(
                "Only after the audit (   ) the fraud come to light.|did|was|had been|has|Correct sentence: Only after the audit did the fraud come to light.",
                "Had we known, we (   ) differently.|would have acted|would act|will act|had acted|Correct sentence: Had we known, we would have acted differently.",
                "The committee insisted that he (   ) present.|be|would be|being|to be|Correct sentence: The committee insisted that he be present.",
                "(   ) no objections, the motion was passed.|There being|There were|It being|Being there were|Correct sentence: There being no objections, the motion was passed.",
                "Little (   ) that the decision would prove costly.|did they realize|they realized|they did realize|realized they|Correct sentence: Little did they realize that the decision would prove costly.",
                "She is, (   ), the most qualified candidate.|if anything|if ever|if any|if so|Correct sentence: She is, if anything, the most qualified candidate.",
                "The data, (   ), do not support the claim.|such as they are|as such are|so they are such|such are as|Correct sentence: The data, such as they are, do not support the claim.",
                "(   ) as it may seem, the plan worked.|Strange|Strangely|Stranger|Strangeness|Correct sentence: Strange as it may seem, the plan worked.",
                "He resigned rather than (   ) the new policy.|accept|accepting to|accepted|have accepting|Correct sentence: He resigned rather than accept the new policy.",
                "It is essential that the form (   ) signed today.|be|would be|being|has|Correct sentence: It is essential that the form be signed today.",
                "(   ) for the storm, we would have arrived on time.|But|If|Unless|Without that|Correct sentence: But for the storm, we would have arrived on time.",
                "The factory, the roof of (   ) collapsed, remains closed.|which|that|what|whose|Correct sentence: The factory, the roof of which collapsed, remains closed.",
                "Such (   ) the demand that stores sold out.|was|did|had|being|Correct sentence: Such was the demand that stores sold out.",
                "So complex (   ) the issue that no one could explain it.|was|did|had|it|Correct sentence: So complex was the issue that no one could explain it.",
                "I'd sooner (   ) than apologize to him.|resign|to resign|resigning|resigned|Correct sentence: I'd sooner resign than apologize to him.",
                "(   ) having read the contract, she signed it.|Not|No|Never to|Without not|Correct sentence: Not having read the contract, she signed it.",
                "The sooner the talks resume, (   ).|the better|better it|it is better|the best|Correct sentence: The sooner the talks resume, the better.",
                "He acted (   ) though nothing had happened.|as|even to|like as|so|Correct sentence: He acted as though nothing had happened.",
                "Under no circumstances (   ) this door be opened.|should|it should|there should|is|Correct sentence: Under no circumstances should this door be opened.",
                "(   ) what you will, the policy has reduced crime.|Say|Saying|Said|To have said|Correct sentence: Say what you will, the policy has reduced crime.");
            return s.Items;
        }

        // =====================================================================
        // GRADE 1  (35: 22 vocabulary, 6 cloze, 7 reading)
        // =====================================================================
        private static List<EikenQuestion> Grade1()
        {
            var s = new SetBuilder(1001);
            s.Vocab(
                "The senator's (   ) speech went on for hours without saying anything of substance.|bombastic|laconic|pithy|reticent|Inflated, empty talk is bombastic.",
                "Her (   ) remarks, only a few words long, settled the debate.|laconic|verbose|florid|rambling|Laconic means using few words.",
                "The regime sought to (   ) all dissent before the election.|quash|cosset|extol|bequeath|To quash is to suppress.",
                "The evidence was too (   ) to support a conviction.|tenuous|cogent|copious|robust|Tenuous means weak.",
                "He is so (   ) that he checks every figure three times.|punctilious|cavalier|slipshod|blithe|Punctilious means very careful about detail.",
                "The treaty was designed to (   ) tensions between the neighbors.|assuage|foment|exacerbate|incite|To assuage is to soothe.",
                "Agitators were accused of trying to (   ) unrest.|foment|mollify|stifle|allay|To foment is to stir up.",
                "The firm's (   ) practices drove smaller rivals out of business.|predatory|philanthropic|placid|parochial|Harmful aggressive competition.",
                "His (   ) lifestyle left him penniless within a decade.|profligate|frugal|austere|abstemious|Profligate means wastefully extravagant.",
                "The professor's theory, once dismissed as (   ), is now widely accepted.|heretical|orthodox|axiomatic|banal|Rejected views are called heretical.",
                "The committee reached a (   ) decision, with not one member objecting.|unanimous|contentious|tentative|lopsided|No objections means unanimous.",
                "The ambassador was known for her (   ), never offending even hostile audiences.|tact|gall|guile|sloth|Tact avoids offense.",
                "The stock's collapse was (   ) by weeks of unusual trading.|presaged|rescinded|redressed|abjured|To presage is to foreshadow.",
                "Parliament voted to (   ) the outdated statute.|repeal|repel|revile|rebuke|Laws are repealed.",
                "The charity's director was arrested for (   ) donations.|embezzling|embellishing|emulating|enunciating|Stealing entrusted funds.",
                "The novel's plot is so (   ) that readers easily lose the thread.|convoluted|lucid|succinct|linear|Convoluted means intricately tangled.",
                "Far from being (   ), the effects of the policy were felt for decades.|ephemeral|enduring|pervasive|indelible|Ephemeral means short-lived.",
                "The critic's (   ) review left the young director deeply hurt.|scathing|fawning|laudatory|tepid|Scathing means harshly critical.",
                "The talks reached an (   ), with neither side willing to yield.|impasse|epitome|accolade|affinity|A deadlock is an impasse.",
                "Investigators had to (   ) through thousands of pages of records.|wade|gloss|fawn|balk|'wade through' means work through laboriously.",
                "The government tried to (   ) over the flaws in its plan.|paper|bank|root|egg|'paper over' means conceal.",
                "He refused to (   ) down, even under intense pressure.|back|sound|narrow|drill|'back down' means concede.");
            s.Cloze(@"The Uses of Forgetting
Memory is usually praised and forgetting regarded as its failure. A growing body of work suggests that this view is (  1  ). A system that retained every detail with equal force would struggle to tell the significant from the trivial. By letting particulars fade, the brain may (  2  ), allowing what was learned in one setting to be applied in another. None of this makes memory loss caused by disease any less devastating. It does imply that ordinary forgetting (  3  ).",
                "Choose the best phrase for (  1  ).|at best incomplete|beyond any dispute|supported by all recent findings|too recent to evaluate|The passage goes on to qualify it.",
                "Choose the best phrase for (  2  ).|extract general patterns|preserve each event verbatim|lose the capacity to learn|confine knowledge to one context|Generalization enables transfer.",
                "Choose the best phrase for (  3  ).|can be a feature rather than a flaw|is indistinguishable from illness|should be prevented at all costs|has no bearing on how we reason|This summarizes the argument.");
            s.Cloze(@"Metrics and Their Discontents
Institutions turn to numerical targets in the hope of replacing favoritism with objectivity. The difficulty is that a measure adopted as a proxy for quality can soon (  4  ). Schools rewarded for test scores may narrow their teaching; hospitals judged on waiting times may reclassify patients. Such responses need not involve outright fraud. They arise because people, quite rationally, (  5  ). Abandoning measurement would restore the very opacity it was meant to cure. A wiser course is to (  6  ).",
                "Choose the best phrase for (  4  ).|become an end in itself|cease to influence behavior|reveal every aspect of performance|eliminate the need for managers|The examples show targets displacing goals.",
                "Choose the best phrase for (  5  ).|attend to whatever is being counted|disregard the rewards on offer|volunteer for unmeasured duties|prefer opacity to advancement|Incentives direct effort.",
                "Choose the best phrase for (  6  ).|treat figures as prompts for judgment, not substitutes|tie all pay to a single indicator|keep the targets secret from auditors alone|multiply penalties until scores rise|A balanced remedy.");
            s.Reading(@"Restoration or Invention?
When conservators clean a centuries-old building, they confront a question that has no purely technical answer: which moment in its life should be recovered? Few monuments survive as first conceived. They have been extended, damaged, repaired, and repurposed, and each intervention is itself part of the historical record.
Nineteenth-century restorers often pursued stylistic unity, removing later additions and supplying features that may never have existed. Their successors reacted by favoring minimal intervention and by making new work distinguishable from old. This principle guards against deception, but it is no formula. Leaving a structure untouched can condemn it to collapse, and a visibly modern repair may dominate the very fabric it was meant to serve. The defensible position is perhaps a modest one: document what is done, prefer what can be undone, and acknowledge that every generation's choices will be judged by the next.",
                "Why is the question of what to recover not merely technical?|Buildings contain layers from many periods, each with historical value.|Modern materials cannot be tested.|Original plans always survive and conflict with law.|Cleaning is never physically possible.|Paragraph one.",
                "What criticism of nineteenth-century restorers is implied?|They could create features with no historical basis.|They refused to remove any additions.|They made repairs too obviously modern.|They documented too much.|Supplying features that may never have existed.",
                "What does the author recommend?|Cautious, recorded, and reversible work.|Strict non-intervention in all cases.|A return to stylistic unity.|Concealing repairs so visitors are not distracted.|Final sentence.");
            s.Reading(@"The Commons Reconsidered
It was long a commonplace that resources shared by many are destined for ruin: each user gains fully from taking more, while the cost is spread across all. From this premise it seemed to follow that only private ownership or state control could prevent depletion. The political scientist Elinor Ostrom challenged the inference by examining communities that had managed irrigation systems, forests, and fisheries for generations.
She did not claim that shared resources are always well governed; many are not. Her contribution was to identify conditions under which cooperation tends to endure, among them clearly defined membership, rules suited to local circumstances, monitoring by people accountable to users, and graduated penalties. The findings resist export as a blueprint. Arrangements that work among neighbors who expect to deal with one another for decades may falter where participants are numerous, transient, and strangers, as is the case with many global problems.",
                "What conclusion did Ostrom's work challenge?|Only private or state control can prevent depletion.|Users gain from taking more of a resource.|Fisheries can be exhausted.|Penalties have any effect on behavior.|Paragraph one.",
                "Which statement reflects Ostrom's position as described?|Communities can manage commons well under certain conditions.|Shared resources are invariably well managed.|Monitoring should be done only by distant officials.|The harshest penalty should apply to a first offense.|Paragraph two.",
                "What can be inferred about many global problems?|Local success may not transfer to them easily.|They are solved by the same rules without change.|They involve too few participants to matter.|They have been resolved by privatization.|Numerous, transient strangers differ from neighbors.",
                "What is meant by saying the findings 'resist export as a blueprint'?|They cannot simply be copied into any setting.|They were never published abroad.|They concern only building plans.|They are contradicted by the examples studied.|Context matters.");
            s.Dialogue(
                "A: The minister's apology struck me as rather hollow.\nB: (   )|Indeed, it sounded more scripted than sincere.|Yes, I was moved by its evident candor.|He should have struck it harder.|True, the hall had a fine echo.|'Indeed, it sounded more scripted than sincere.' is the natural reply.",
                "A: I fear we've bitten off more than we can chew.\nB: (   )|Then let's narrow the scope while we still can.|Excellent, let's take on two more contracts.|I did warn you about the tough steak.|So the workload is trivially small.|'Then let's narrow the scope while we still can.' is the natural reply.",
                "A: She gave us the runaround for a week.\nB: (   )|Stonewalling usually means there's something to hide.|How refreshing to get a straight answer.|I didn't know she coached athletics.|So she was forthright from the start.|'Stonewalling usually means there's something to hide.' is the natural reply.",
                "A: The auditors are bound to pick holes in this.\nB: (   )|We'd better shore up the weak points first.|Then let's hand it over unchecked.|I'll ask them to bring a shovel.|Good, it's beyond reproach.|'We'd better shore up the weak points first.' is the natural reply.",
                "A: He has a knack for stealing other people's thunder.\nB: (   )|Yes, he upstaged the bride at her own wedding.|He should report it to a meteorologist.|True, he always shuns the limelight.|I admire how he credits everyone else.|'Yes, he upstaged the bride at her own wedding.' is the natural reply.",
                "A: I'd take that forecast with a grain of salt.\nB: (   )|Quite. Their record is patchy at best.|Yes, it's flawless and needs no scrutiny.|I've cut down on sodium, actually.|Then we should stake everything on it.|'Quite. Their record is patchy at best.' is the natural reply.",
                "A: The negotiations are hanging by a thread.\nB: (   )|One misstep could sink the whole deal.|So success is all but guaranteed.|Shall I fetch a needle?|Good, they've been concluded.|'One misstep could sink the whole deal.' is the natural reply.",
                "A: I'm loath to rock the boat at this point.\nB: (   )|Silence now may cost us more later.|I get seasick too.|Then by all means keep protesting loudly.|The harbor is closed anyway.|'Silence now may cost us more later.' is the natural reply.",
                "A: His account doesn't quite add up.\nB: (   )|There are glaring gaps in the timeline.|Yes, it's consistent in every detail.|He never was good at long division.|So you find it wholly convincing.|'There are glaring gaps in the timeline.' is the natural reply.",
                "A: They've been resting on their laurels for years.\nB: (   )|And their rivals have been quick to capitalize.|Which explains their relentless innovation.|Laurel makes a poor mattress.|So they've never succeeded at anything.|'And their rivals have been quick to capitalize.' is the natural reply.",
                "A: The proposal is, to put it mildly, ambitious.\nB: (   )|You mean it's wildly unrealistic.|You mean it's far too modest.|You mean it was mildly seasoned.|You mean nothing could be simpler.|'You mean it's wildly unrealistic.' is the natural reply.",
                "A: I didn't mean to put you on the spot.\nB: (   )|No matter. I'd have had to answer eventually.|Yes, the spot was very comfortable.|You're right, it left a stain.|Good, because you never asked me anything.|'No matter. I'd have had to answer eventually.' is the natural reply.",
                "A: We're splitting hairs at this stage.\nB: (   )|Fine, let's return to the substantive issue.|I'll call my barber.|Yes, this difference is momentous.|Then let's debate the commas all night.|'Fine, let's return to the substantive issue.' is the natural reply.",
                "A: Her resignation came out of the blue.\nB: (   )|Nobody had the slightest inkling.|It had been announced for months.|Yes, the sky was lovely that day.|We all saw it coming a mile off.|'Nobody had the slightest inkling.' is the natural reply.",
                "A: The policy has backfired spectacularly.\nB: (   )|It has worsened the very problem it targeted.|So it achieved everything intended.|Call the fire department at once.|Yes, a resounding triumph.|'It has worsened the very problem it targeted.' is the natural reply.",
                "A: I suppose I'll have to eat my words.\nB: (   )|Well, few expected the plan to work.|Shall I bring you a dictionary and a fork?|Yes, you were proved entirely right.|You haven't said anything all year.|'Well, few expected the plan to work.' is the natural reply.",
                "A: The committee is dragging its feet again.\nB: (   )|At this rate, nothing will be decided before spring.|Such brisk efficiency is rare.|They ought to buy better shoes.|So the vote is already over.|'At this rate, nothing will be decided before spring.' is the natural reply.",
                "A: He's clearly angling for a promotion.\nB: (   )|That would explain the sudden enthusiasm.|I hear the fishing is good this season.|Yes, he has flatly declined to advance.|So he wishes to be demoted.|'That would explain the sudden enthusiasm.' is the natural reply.",
                "A: I can't make head or tail of this contract.\nB: (   )|The legalese is impenetrable, isn't it?|Yes, it's admirably lucid.|Try flipping a coin over it.|So you grasped it at a glance.|'The legalese is impenetrable, isn't it?' is the natural reply.",
                "A: We'll cross that bridge when we come to it.\nB: (   )|Still, a contingency plan wouldn't hurt.|The bridge was repaired last week.|Yes, let's swim instead.|Agreed, we crossed it yesterday.|'Still, a contingency plan wouldn't hurt.' is the natural reply.");
            s.Grammar(
                "Were the plan (   ), thousands would lose their homes.|to proceed|proceeding|proceeded|proceed|Correct sentence: Were the plan to proceed, thousands would lose their homes.",
                "(   ) be it from me to question your judgment.|Far|So|As|Long|Correct sentence: Far be it from me to question your judgment.",
                "Not for one moment (   ) his sincerity.|did I doubt|I doubted|I did doubt|doubted I|Correct sentence: Not for one moment did I doubt his sincerity.",
                "The firm is in dire straits, (   ) its recent layoffs.|witness|witnessed|witnesses|to witness|Correct sentence: The firm is in dire straits, witness its recent layoffs.",
                "(   ) that as it may, the deadline stands.|Be|Being|Is|Were|Correct sentence: Be that as it may, the deadline stands.",
                "Try (   ) he might, he could not recall the name.|as|so|if|that|Correct sentence: Try as he might, he could not recall the name.",
                "The risks are considerable, not (   ) say alarming.|to|for|at|by|Correct sentence: The risks are considerable, not to say alarming.",
                "No matter the cost, the work must go on, come what (   ).|may|will|might have|shall be|Correct sentence: No matter the cost, the work must go on, come what may.",
                "She would not so (   ) as look at me.|much|far|long|well|Correct sentence: She would not so much as look at me.",
                "(   ) had the ink dried than the terms were changed.|No sooner|Hardly|Scarcely|Barely|Correct sentence: No sooner had the ink dried than the terms were changed.",
                "His is a talent the (   ) of which is rarely seen.|like|alike|likely|liking|Correct sentence: His is a talent the like of which is rarely seen.",
                "Lest the error (   ) repeated, we revised the manual.|be|would|is being|will be|Correct sentence: Lest the error be repeated, we revised the manual.",
                "He is nothing if (   ) persistent.|not|no|never|none|Correct sentence: He is nothing if not persistent.",
                "Suffice it to (   ) that the trip was eventful.|say|saying|said|be said to|Correct sentence: Suffice it to say that the trip was eventful.",
                "All (   ) told, the venture was a success.|things|thing was|that|is|Correct sentence: All things told, the venture was a success.",
                "(   ) the weather what it was, we stayed in.|The|With|For|Being|Correct sentence: The the weather what it was, we stayed in.",
                "So (   ) from deterring him, the failure spurred him on.|far|much|long|well|Correct sentence: So far from deterring him, the failure spurred him on.",
                "The verdict, if (   ), only deepened the controversy.|anything|any|something|ever|Correct sentence: The verdict, if anything, only deepened the controversy.",
                "(   ) did she know what awaited her.|Little|Few|Less of|Small|Correct sentence: Little did she know what awaited her.",
                "Would that he (   ) here to see this.|were|is|will be|has been|Correct sentence: Would that he were here to see this.");
            return s.Items;
        }
    }
}