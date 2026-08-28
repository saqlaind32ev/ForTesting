using System.Collections.Generic;

namespace Utilities
{
    public static class ProfanityCheck
    {

        #region ExplicitWords

        private static List<string> _explicitNames = new List<string>()
        {
            // English
            "virgin", "2girls1cup", "anal", "anus", "arsehole", "ass",
            "babyjuice", "ballgag", "ballkicking", "balllicking", "ballsack", "bastard",
            "beaner", "beavercleaver", "beaverlips", "beastiality", "bestiality", "bigblack", "bigbreasts",
            "bigknockers", "bigtits", "bimbos", "birdlock", "bitch", "blackcock", "blowjob", "bollocks",
            "boner", "boobs", "bootycall", "brunetteaction", "bukkake", "bulldyke", "bulletvibe",
            "bullshit", "busty", "butt", "buttcheeks", "butthole", "clit", "clitoris", "clusterfuck",
            "cock", "coon", "creampie", "cum", "cunnilingus", "cunt", "deepthroat", "dick", "dildo",
            "dirty", "doggie", "penetration", "hump", "ejaculation", "erotic", "escort", "fag", "fecal",
            "fellatio", "feltch", "femalesquirting", "femdom", "fisting", "footfetish", "footjob", "fuck",
            "fudgepacker", "gangbang", "gay", "genitals", "giantcock", "goddamn", "goldenshower",
            "groupsex", "g-spot", "guro", "hardcore", "hentai", "hooker", "horny", "hotchick", "humping",
            "intercourse", "jackoff", "jellydonut", "jerkoff", "jizz", "juggs", "livesex", "lovemaking",
            "masturbate", "milf", "missionaryposition", "motherfucker", "nigga", "nigger", "nimphomania",
            "nipple", "nipples", "nsfw", "nude", "nudity", "oneguyonejar", "orgasm", "paedophile",
            "paki", "panties", "panty", "pedophile", "pegging", "penis", "pieceofshit", "pikey", "pissing",
            "pleasurechest", "porn", "porno", "pornography", "pubes", "pussy", "rape", "raping", "rapist",
            "rectum", "reversecowgirl", "rimjob", "rimming", "scat", "semen", "sex", "shavedbeaver",
            "shavedpussy", "shemale", "shit", "shitblimp", "shitty", "shota", "shrimping", "skeet", "slut",
            "snowballing", "spreadlegs", "spunk", "strapon", "stripclub", "styledoggy", "suck", "tastemy",
            "teabagging", "threesome", "throating", "tiedup", "tightwhite", "tit", "tits", "titties",
            "titty", "topless", "tosser", "tubgirl", "tushy", "twat", "twink", "twinkie", "upskirt",
            "vagina", "viagra", "vibrator", "violetwand", "vulva", "wank", "wetback", "wetdream", "whitepower",
            "whore", "wrappingmen", "wrinkledstarfish", "xx", "xxx", "yellowshowers", "yiffy", "zoophilia",

            // Russian
            "хуй", "хуесос", "ебать", "ебаный", "ебаться", "блядь", "пизда", "пиздец", "сучка", "сука",
            "долбоеб", "гандон", "мразь", "мудак", "ебало", "жопа", "чмо", "шалава", "пидор", "педераст",
            "залупа", "охуеть", "выебать", "ебануть", "ебануться", "срать", "говно", "уебан", "пидорас",
            "хуйня", "блядина", "еблан", "блядун", "сучара",

            // Japanese
            "くそ", "ばか", "ちくしょう", "しね", "まぬけ", "くたばれ", "やりまん", "やりちん", "ばかやろう",
            "このやろう", "ふざけるな", "アホ", "キチガイ", "しねえ", "まんこ", "チンコ", "クソ野郎", "ぶっころす",
            "デブ", "じごくにおちろ", "やりにげ", "くそくらえ", "うざい", "バカ野郎",

            // Korean
            "씨발", "씨발놈", "씨발년", "좆", "좆같은", "지랄", "개새끼", "개년", "병신", "미친놈", "미친년",
            "씹새끼", "썅", "꺼져", "죽어", "새끼", "씹할", "씹창", "좆까", "좆만한", "좆밥", "쌍놈", "개자식",
            "개같이", "개판", "좆나", "개좆", "똥개", "씹쌔", "니미",

            // Spanish
            "puta", "puto", "coño", "mierda", "chingar", "joder", "pendejo", "gilipollas", "cabron", "culero",
            "hijo de puta", "zorra", "malparido", "pinche", "mamón", "verga", "mamahuevo", "mierdero", "estúpido",
            "imbécil", "carajo", "maricón", "chingado", "pichar", "maldito", "perra", "pendeja", "cagada", "culo",
            "me cago en", "zarrapastroso",

            // Turkish
            "siktir", "orospu", "amcık", "göt", "sik", "kahpe", "yarrak", "şerefsiz", "pezevenk", "ananı",
            "sikik", "orospu çocuğu", "mal", "aptal", "kancık", "oç", "amına koyim", "ibne", "gavat", "puşt",
            "sikerim", "boka sokmak", "sikişmek", "eşek", "götoş", "dalyarak", "sikim", "amcık surat",
            "anasını satayım", "götoğlanı", "taşşak", "boktan", "boku çıkmak",

            // Portuguese
            "caralho", "porra", "buceta", "merda", "arrombado", "piranha", "vagabunda", "filho da puta", "puta",
            "desgraçado", "viado", "cacete", "bosta", "foder", "fudido", "cuzão", "otário", "pilantra",
            "safado", "xoxota", "puta que pariu", "cu", "rola", "caralhinho", "vai se foder", "desgraça",
            "foda-se", "sacanagem", "burra", "sacana", "putaça", "boquete",

            // English Variants with Number Substitutions
            "nigg3r", "ni66a", "n1gga", "n1gg3r", "n1g", "n199a", "n199er",
            "f*ck", "f@ck", "f#ck", "fu(k", "fuxk", "f|uck", "phuck", "fuk",
            "c*nt", "c@nt", "c#nt", "cu*t", "cu^t", "kun7", "kuht",
            "sh1t", "sh*t", "sh!t", "5hit", "shi7", "s|-|it", "shi+", "sнit",
            "a$$", "a55", "@ss", "a5s", "4ss", "assh0le", "4sshole", "4$$hole",
            "b1tch", "b*tch", "b!tch", "b17ch", "b|tch", "b!+ch", "bich",
            "wh0re", "wh*re", "wh@re", "wh0r3", "whor3", "wh0re", "w|-|ore",
            "d1ck", "d!ck", "di(k", "dixk", "d|ck", "d1k", "d!xk",
            "slut", "slu+", "slvt", "5lut", "s|ut", "sl*ut",
            "p*ssy", "p@ssy", "pussy", "pu55y", "pu$sy", "puss¥", "pussi",
            "a$$hole", "@$$hole", "a55hole", "a$$h0le", "@$$h0le", "a5shole",
            "j3rk", "j3rkoff", "jerk0ff", "j3rkoff", "j@ckoff", "jack0ff", "j@ck@ss",
            "p3n1s", "p3ni$", "p3n15", "pen1s", "p@nis", "peni5", "p3n!s",
            "b@stard", "b@st@rd", "b4stard", "ba5tard", "ba$tard",
            "d@mn", "d@mnit", "d4mn", "d@mit", "damit", "d@mn!t",
            "sh17", "5h!t", "sh1+", "sh@t", "sht", "shy+",
            "h3ll", "he11", "he|l", "h311", "h3||", "hel1", "hel|",
            "f@ggot", "f4ggot", "f@g", "fa66ot", "fa99ot", "fa660t",
            "dumb@ss", "dumb@55", "dumb4$$", "dum8ass", "dumb@$$", "dumass",
            "j@ckass", "j4ck@ss", "jack@$$", "jackass", "j4kass",
            "b@ng", "b@stard", "b4ng", "b4$tard", "b@rd", "b@ng!",

            // Russian Variants with Number Substitutions
            "ху*й", "хуи", "хyй", "хуй", "xуй", "x*y", "x/uy", "xyui",
            "ёб@ть", "ёб*ть", "е6ать", "е*ать", "yбaть", "ёбn", "eб@ть",
            "п@зда", "п#зда", "пи6да", "п3зда", "pи3да", "p!зда", "пи$дa",
            "бл@дь", "бл@ть", "блядь", "6лять", "б*дь", "бл@dь",
            "сука", "cyк@", "cyкa", "с*кa", "сyка", "cyka", "suka",

            // Japanese Variants with Number Substitutions
            "くそ", "く*そ", "く@そ", "クソ", "ク$ソ", "kuso", "kuz0",
            "ばか", "バカ", "8か", "ば@か", "b4ka", "baka", "b@ka",
            "ちくしょう", "ちくしょ*", "ちくし0う", "chikusyo", "ch!ku5ho",
            "しね", "死ね", "し@ね", "sh!ne", "shi/9e", "しねえ",

            // Korean Variants with Number Substitutions
            "씨발", "ㅅㅂ", "씨*발", "시*발", "씹발", "cibal", "si6al",
            "좆", "좃", "ㅈ같", "좇", "jot", "jo*t", "jot같", "jot같은",
            "병신", "ㅂㅅ", "벵신", "변@신", "byungshin", "bye0ng",
            "개새끼", "개색기", "개@끼", "gae새끼", "ga3새끼", "gae새ki",

            // Spanish Variants with Number Substitutions
            "p*ta", "pu7a", "put@", "pvt@", "p#ta", "put@", "put0",
            "pendejo", "p3ndejo", "pendej@", "pend3jo", "pend@jo", "pend3j@",
            "mierd@", "mierd0", "m13rda", "mierd@", "mi3rd@", "mi3rd4",
            "chinga", "ching@", "ching@r", "ching0", "ching@", "ch!nga",

            // Turkish Variants with Number Substitutions
            "si*tir", "si**tir", "siktir", "s*k", "5iktir", "si6tir", "s1kt1r",
            "oro5pu", "oro5p*", "or0spu", "0ros*pu", "oros*pu", "or0$pu",
            "y@rrak", "yar@k", "yar*ak", "yar@k", "yarak", "yar#k",
            "ş3r3fsiz", "şerefs!z", "şere*fsiz", "şeref5iz", "şeref$iz",

            // Portuguese Variants with Number Substitutions
            "puta", "put@", "pvt@", "p*t@", "p0rra", "porr@", "porr4",
            "m3rda", "m#rda", "m!rda", "me*da", "m3rda", "merda",
            "fdp", "f!lho d@ p*ta", "fi1ho da pu7a", "filho da pvt@",
            "c@ralho", "car4lho", "c*ralho", "car@lh0", "caralho", "k@ralho",
            "desgr4ça", "d3sgraça", "d3$graça", "desgraca", "d3sgrac@",
            "s@cana", "s@c@na", "sac@na", "sacan@", "s4can@", "sacanag3m",

            // English Explicit Words with Variants
            "f*ck", "f@ck", "f#ck", "fu*k", "f*uk", "fu#k", "fu(k", "fuxk", "fuc*", "fuc#", "fuc|<", "fuc!", "f@*k",
            "sh*t", "sh@t", "s#it", "s!*t", "s|-|it", "sh1t", "sh*t", "shyt", "sнit",
            "a$$", "@ss", "4ss", "a5s", "a$s", "a55", "a5$", "a$$hole", "@$$hole", "a55hole", "@$$h0le", "a55h0le",
            "b*tch", "b!tch", "bi+ch", "b1tch", "b#tch", "b*tch", "b*tch", "bitch!", "bi7ch",
            "d*ck", "d!ck", "di(k", "d!ck", "d!xk", "d|ck", "d1ck", "dixk", "d|ck",
            "p*ssy", "pu$$y", "p@ssy", "pussy", "pu5sy", "p*$$y", "pu$$¥", "p*ssy", "pus$y", "p@ss¥",
            "wh0re", "wh*re", "wh@re", "wh0r3", "wh0re", "wh0|2e", "wh0+e", "wh*re",
            "j3rk", "j3rk0ff", "jerk0ff", "j3rk0ff", "j@ckoff", "jack0ff", "jack@$$", "j@ck@ss",
            "sl*t", "slut", "slu7", "slvt", "sl*t", "s1ut", "slu+", "5lut",
            "c*nt", "c@nt", "c*n+", "c#nt", "cu*t", "cu^t", "cun+",
            "b@stard", "b@st@rd", "ba$tard", "b4stard", "bast@rd",
            "c0ck", "c0*k", "c*ck", "c@ck", "c@k", "c0(k", "c0c|<",
            "d@mn", "d@mnit", "damn!", "d4mn", "dam@t", "d@mmit", "d@mit",
            "s0b", "s*n of a b!tch", "s0nofa", "s0n 0f @", "sonof@bi7ch", "sonofb!tch",
            "f@ggot", "f4ggot", "f@got", "fagg0t", "f@g0t", "fa66ot", "fa99ot", "fa**0t",
            "j@ck@ss", "j@ck*ss", "j4ck@ss", "jack@$$", "j4k@ss", "jackass!",
            "p*ss", "piss", "p!ss", "p1ss", "p!$$", "p!ssed",
            "t1ts", "ti*s", "titz", "t*tz", "t!ts", "titz", "t!tts",
            "a$$hat", "@$$h@t", "@ssh@t", "a5shat", "a$$hat",
            "d*mn", "d@mn", "d4mn", "d*mnit", "d@mnit", "dam@mit",
            "d*mnit", "damnit!", "d@mmit", "d@mnit",
            "p3n1s", "p3ni$", "p3n15", "peni$", "p@nis", "peni$", "p3n!s",
            "cl*t", "c1it", "cli+", "clit!", "cl@t", "c1it", "c|it", "cl*t", "cl#t",
            "b0llocks", "boll0cks", "b0ll0ck$", "boll*cks", "boll@cks", "b*llocks",
            "f*ggot", "f@g", "fa9got", "faggot", "fa99ot",
            "sh1t", "5hit", "sh*t", "shi7", "sнit", "shi+", "s|-|it", "sh*t",
            "h3ll", "he11", "h3|l", "h311", "he||", "hel1", "hel1!",
            "wh*re", "wh@re", "wh0r3", "whore", "whor@", "wh*r3", "higgers",

            // Roman Urdu
            "behnchod", "bhenchod", "bhen ke lode", "bhen ke", "behn", "behen", "chutiya", "chutiye", "chuti",
            "lanat", "haramzada", "haramzadi", "harami", "loda", "lund", "madarchod", "maa ki", "maa ke lode",
            "mujra", "randi", "randi khana", "sala", "saala", "kameena", "kanjar", "kutti", "kutta", "pagal", 
            "ullu ke pathe", "gand", "gandu", "bakwas", "ghatiya", "chichora", "zaleel", "chappal chor", "lafanga",
            "chawal", "besharam", "behaya"
        };

        #endregion
        
        #region AllowedWords

        private static List<string> _allowedNames = new List<string>()
            { "maliha", "qasimassad"};
        
        #endregion

        public static bool IsValid(string username)
        {
            var selectedName = username.ToLower();

            if (string.IsNullOrWhiteSpace(selectedName))
                return false;

            for (int i=0; i<_allowedNames.Count; i++)
            {
                if (selectedName == _allowedNames[i])
                    return true;
            }

            for(int i=0; i<_explicitNames.Count; i++)
            {
                if (selectedName.Contains(_explicitNames[i]))
                    return false;
                if (selectedName.Length <= 1)
                    return false;
            }
            return true;
            
        }
    }
}