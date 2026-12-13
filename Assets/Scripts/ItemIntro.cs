using System.Collections.Generic;

// 買完東西後顯示的簡介（中英對照，給外國朋友看）
public class ItemIntro
{
    public string zh;
    public string en;

    public ItemIntro(string zh, string en)
    {
        this.zh = zh;
        this.en = en;
    }

    static Dictionary<string, ItemIntro> all;

    public static ItemIntro Get(string item)
    {
        if (all == null) all = Build();
        return all.TryGetValue(item, out var intro) ? intro : null;
    }

    static Dictionary<string, ItemIntro> Build() => new Dictionary<string, ItemIntro>
    {
        // ---------- 美食街：小吃 ----------
        { "炸雞排", new ItemIntro(
            "台灣夜市的代表小吃，一塊雞排常常比臉還大。外皮酥脆、裡面多汁，最後撒上胡椒粉或辣椒粉。",
            "Taiwan's iconic night market snack: a chicken cutlet often bigger than your face, crispy outside and juicy inside.") },
        { "甘梅薯條", new ItemIntro(
            "炸得酥脆的地瓜薯條，撒上酸酸甜甜的梅子粉，是很台灣的口味。",
            "Crispy sweet potato fries dusted with sweet-and-sour plum powder.") },
        { "珍珠奶茶", new ItemIntro(
            "1980 年代在台灣發明，現在紅遍全世界。黑色的「珍珠」是用木薯粉做的，口感 QQ 有嚼勁。",
            "Invented in Taiwan in the 1980s. The chewy black 'pearls' are tapioca balls made from cassava starch.") },
        { "木瓜牛奶", new ItemIntro(
            "把新鮮木瓜和牛奶一起打成果汁，香濃滑順，是台灣老牌的夜市飲料。",
            "Fresh papaya blended with milk — a creamy classic Taiwanese drink.") },
        { "冬瓜茶", new ItemIntro(
            "用冬瓜和黑糖長時間熬煮成的古早味飲料，甜甜的，很消暑。",
            "An old-fashioned drink made by simmering winter melon with brown sugar.") },
        { "脆皮臭豆腐", new ItemIntro(
            "豆腐泡在發酵的滷水裡，聞起來很臭、吃起來很香。炸得外酥內軟，配台式泡菜一起吃。",
            "Tofu fermented in a special brine — smelly but delicious. Fried crispy and served with pickled cabbage.") },
        { "麻辣臭豆腐", new ItemIntro(
            "把臭豆腐放進麻辣湯裡煮，加上鴨血和酸菜，湯頭香麻夠味。",
            "Stinky tofu simmered in a numbing-spicy broth with duck blood cubes.") },
        { "大腸包小腸", new ItemIntro(
            "「台式熱狗堡」：用糯米腸當麵包，中間夾一條烤香腸，再加小黃瓜、酸菜和蒜片。",
            "The 'Taiwanese hot dog': a grilled sausage tucked inside a sticky rice sausage instead of a bun.") },
        { "烤香腸", new ItemIntro(
            "台灣香腸偏甜，帶著酒香，炭烤後外皮焦香，常配一瓣生蒜頭一起吃。",
            "Taiwanese sausage is sweet and slightly boozy; locals eat it with a clove of raw garlic.") },
        { "胡椒餅", new ItemIntro(
            "麵皮包著胡椒豬肉和大量青蔥，貼在大陶甕的內壁上烤，咬下去肉汁很燙！",
            "A pepper-pork bun baked on the inside wall of a hot clay oven. Careful — the juice is hot!") },
        { "地瓜球", new ItemIntro(
            "地瓜泥加木薯粉搓成小球下去炸，炸的時候一直用漏勺壓，它就會膨脹成空心，又 Q 又脆。",
            "Sweet potato balls that puff up and become hollow because the vendor keeps pressing them while frying.") },
        { "蛋黃芋餅", new ItemIntro(
            "芋頭泥裡包著鹹蛋黃，炸到外酥內鬆，一咬就流出香鹹的蛋黃。",
            "Fried taro cakes stuffed with salted egg yolk.") },
        { "刈包", new ItemIntro(
            "被叫做「台灣漢堡」：白白軟軟的蒸饅頭夾滷五花肉、酸菜、花生粉和香菜。",
            "The 'Taiwanese burger': a fluffy steamed bun with braised pork belly, pickled greens, peanut powder and cilantro.") },
        { "夜市牛排", new ItemIntro(
            "用燒得滾燙的鐵盤裝著牛排、麵和荷包蛋，淋上醬汁會「滋滋」作響。",
            "Steak served on a sizzling iron plate with noodles and a fried egg — the sauce sizzles loudly!") },
        { "炸彈蔥油餅", new ItemIntro(
            "厚厚的蔥油餅中間打一顆半熟蛋，咬下去蛋黃像炸彈一樣流出來。",
            "A thick scallion pancake with a runny egg inside — it 'explodes' when you bite it.") },
        { "烤魷魚", new ItemIntro(
            "整隻魷魚插在竹籤上炭烤，刷上甜辣醬，邊烤邊冒出香味。",
            "A whole squid on a stick, grilled over charcoal and brushed with sweet chili sauce.") },
        { "潤餅捲", new ItemIntro(
            "薄薄的麵皮捲著高麗菜、豆芽、蛋酥、肉和花生糖粉，有點像台灣版的捲餅。",
            "A Taiwanese spring roll: a paper-thin crepe filled with cabbage, sprouts, egg, pork and peanut powder.") },
        { "藥燉排骨", new ItemIntro(
            "用當歸、枸杞等十幾種中藥材燉排骨，湯頭深色帶藥香，冬天特別受歡迎。",
            "Pork ribs stewed with a dozen Chinese herbs like angelica and goji — warming and aromatic.") },
        { "蚵仔煎", new ItemIntro(
            "鮮蚵加上蛋和青菜，用地瓜粉水煎成 QQ 的餅，最後淋上甜辣醬。",
            "Oyster omelette: oysters, egg and greens bound with chewy sweet potato starch, topped with a sweet red sauce.") },
        { "蝦仁煎", new ItemIntro(
            "做法和蚵仔煎一樣，只是把蚵仔換成彈牙的蝦仁。",
            "Same as the oyster omelette, but made with springy shrimp.") },
        { "鹽酥雞", new ItemIntro(
            "一口大小的炸雞塊，和九層塔一起炸，撒胡椒鹽。可以自己挑豆干、甜不辣、青菜一起炸。",
            "Bite-sized fried chicken tossed with fried basil and salt-pepper. You pick extra items to fry too.") },
        { "炸魷魚", new ItemIntro(
            "整隻魷魚裹粉酥炸，外酥內 Q，撒上胡椒鹽。",
            "A whole squid battered and deep-fried until crispy.") },
        { "炸四季豆", new ItemIntro(
            "鹽酥雞攤的經典配角，四季豆炸過後撒胡椒鹽和蒜末。",
            "A classic side at fried chicken stalls: green beans fried with garlic and salt-pepper.") },
        { "烤玉米", new ItemIntro(
            "整根玉米用炭火慢慢烤，一邊刷特製的醬油醬料，烤到焦香，帶點辣味。",
            "Corn on the cob slowly grilled over charcoal and brushed again and again with a savory soy-based sauce.") },
        { "花生豆花", new ItemIntro(
            "嫩到快化掉的豆花，淋上黑糖水，加上煮得軟爛的花生。",
            "Silky tofu pudding in brown sugar syrup, topped with soft-cooked peanuts.") },
        { "芒果冰", new ItemIntro(
            "雪花般的剉冰上堆滿新鮮芒果，再淋煉乳、放一球冰淇淋，是台灣夏天的代表甜點。",
            "A mountain of shaved ice piled with fresh mango, condensed milk and ice cream.") },
        { "雞蛋糕", new ItemIntro(
            "用有造型的鐵模烤出來的小蛋糕，常見小雞、小熊的形狀，外脆內軟。",
            "Little cakes baked in cute-shaped iron molds — crispy outside, fluffy inside.") },
        { "車輪餅", new ItemIntro(
            "圓圓像車輪的小餅，中間包紅豆或奶油餡，是很多人的童年點心。",
            "Round 'wheel cakes' filled with red bean or custard.") },
        { "草莓糖葫蘆", new ItemIntro(
            "新鮮草莓串在竹籤上，裹上一層熬好的糖漿，冷卻後變成脆脆的糖殼。",
            "Fresh strawberries on a stick, coated in hot syrup that hardens into a crunchy candy shell.") },
        { "棉花糖", new ItemIntro(
            "砂糖放進高速旋轉的機器加熱，噴出細細的糖絲，用竹籤捲成一大朵。",
            "Sugar is melted and spun into thin threads, then wound onto a stick like a cloud.") },
        { "綜合滷味", new ItemIntro(
            "自己用夾子挑想吃的食材：豆干、海帶、米血、麵、青菜……老闆放進滷汁裡加熱，再拌醬。",
            "Pick your own items — tofu, kelp, noodles, veggies — and the vendor heats them in a savory braising broth.") },
        { "鴨血豆腐", new ItemIntro(
            "鴨血和豆腐在滷汁裡燉到入味，口感滑嫩。",
            "Duck blood cubes and tofu simmered until they soak up the broth.") },
        { "生煎包", new ItemIntro(
            "大平底鍋上一次煎好幾十顆，底部煎得酥脆，上面是軟軟的包子，咬一口會爆出肉汁。",
            "Pan-fried buns cooked by the dozen: crispy bottom, soft top and juicy filling.") },
        { "章魚燒", new ItemIntro(
            "從日本傳來的小吃，在半圓形的鐵板裡把麵糊和章魚烤成一顆顆圓球。",
            "Originally from Japan: batter balls with octopus, cooked in a half-sphere iron pan.") },
        { "鹹水雞", new ItemIntro(
            "煮熟放涼的雞肉和各種燙青菜，跟蔥、蒜、胡椒鹽一起拌，清爽不油膩。",
            "Chilled poached chicken and blanched vegetables tossed with scallion, garlic and pepper salt.") },
        { "檸檬愛玉", new ItemIntro(
            "愛玉是台灣特有植物的種子，搓洗出來的汁液會自然凝固成透明果凍，加檸檬汁超消暑。",
            "Aiyu jelly comes from the seeds of a fig plant native to Taiwan; it sets naturally into a clear jelly.") },
        { "甘蔗汁", new ItemIntro(
            "整根甘蔗放進機器現榨，甜甜的帶點青草香。",
            "Fresh sugarcane pressed right in front of you.") },
        { "大腸麵線", new ItemIntro(
            "細細的紅麵線煮在勾芡的柴魚湯裡，加上滷大腸，最後放蒜泥、香菜和烏醋。",
            "Thin vermicelli in a thick bonito broth with braised pork intestine, topped with garlic and cilantro.") },
        { "水果切盤", new ItemIntro(
            "台灣是水果王國，夜市常有切好的西瓜、鳳梨、芭樂，有時還附上梅子粉沾著吃。",
            "Taiwan is famous for fruit — watermelon, pineapple and guava, sometimes with plum powder for dipping.") },
        { "草莓可麗餅", new ItemIntro(
            "台灣夜市的可麗餅是脆的！薄餅皮烤到酥脆後捲成甜筒狀，包奶油和草莓。",
            "Taiwanese crepes are crispy — rolled into a cone and filled with cream and strawberries.") },
        { "巧克力香蕉可麗餅", new ItemIntro(
            "酥脆可麗餅包香蕉片，再淋上巧克力醬。",
            "A crispy crepe cone with banana slices and chocolate sauce.") },

        // ---------- 美食街：商品 ----------
        { "台灣T恤", new ItemIntro("印著「TAIWAN」或「台灣」字樣的 T 恤，是很受觀光客歡迎的紀念品。",
            "A T-shirt printed with 'TAIWAN' — a favorite souvenir for visitors.") },
        { "藍白拖", new ItemIntro(
            "藍色鞋帶、白色鞋底的橡膠拖鞋，幾乎每個台灣家庭都有一雙，被稱為「台灣的國民拖鞋」。",
            "Blue-and-white rubber slippers found in almost every Taiwanese home — a national icon.") },
        { "漁夫帽", new ItemIntro("帽簷一圈往下垂的帽子，可以遮陽，最近很流行。",
            "A bucket hat with a downward brim — trendy and great for sun.") },
        { "編織手鍊", new ItemIntro(
            "用彩色的線和珠珠手工編成的手鍊，常被當作幸運手鍊。",
            "A hand-woven bracelet of colorful thread and beads, often worn for luck.") },
        { "造型髮夾", new ItemIntro("做成小熊、蝴蝶結等可愛造型的髮夾。", "Cute hair clips shaped like bears and bows.") },
        { "珍奶耳環", new ItemIntro("做成迷你珍珠奶茶的耳環，很有台灣特色。", "Earrings shaped like tiny bubble teas — very Taiwanese!") },
        { "鳳梨酥", new ItemIntro(
            "台灣最有名的伴手禮。方形的奶油酥皮包著鳳梨內餡，酸酸甜甜。",
            "Taiwan's most famous souvenir: a buttery square pastry filled with pineapple jam.") },
        { "牛軋糖", new ItemIntro(
            "用麥芽糖、蛋白和奶粉做成的軟糖，裡面有烤花生，奶香很濃。",
            "A chewy milk candy packed with roasted peanuts.") },
        { "高山茶葉", new ItemIntro(
            "台灣高山上種的烏龍茶，像阿里山茶，香氣清新，是很受歡迎的伴手禮。",
            "High-mountain oolong tea from places like Alishan, known for its floral aroma.") },
        { "墨鏡", new ItemIntro("夜市常見的平價墨鏡，各種造型都有。", "Affordable sunglasses in all kinds of styles.") },
        { "派對眼鏡", new ItemIntro("大大的愛心造型眼鏡，拍照很好玩。", "Giant heart-shaped party glasses — great for photos.") },
        { "手機殼", new ItemIntro("各種可愛圖案的手機殼，夜市的價格通常比店裡便宜。", "Phone cases with fun designs, usually cheaper than in stores.") },
        { "充電線", new ItemIntro("出門在外很實用的手機充電線。", "A handy phone charging cable.") },
        { "竹蜻蜓", new ItemIntro(
            "古早的竹製玩具，雙手一搓竹桿，它就會像直升機一樣飛起來。",
            "A traditional bamboo toy — rub the stick between your hands and it flies like a helicopter.") },
        { "陀螺", new ItemIntro(
            "木頭做的傳統陀螺，纏上繩子用力一甩，就會在地上轉個不停。",
            "A wooden spinning top — wind a string around it and throw it to spin.") },
        { "泡泡槍", new ItemIntro("按下去就會噴出一大串泡泡的玩具槍。", "A toy gun that shoots streams of bubbles.") },
        { "零錢包", new ItemIntro("做成小動物造型的拉鍊零錢包。", "A zippered coin purse shaped like a cute animal.") },
        { "側背包", new ItemIntro("小巧的斜背包，逛夜市時放手機和錢包剛好。", "A small crossbody bag — perfect for a night market walk.") },

        // ---------- 老街 ----------
        { "彈珠汽水", new ItemIntro(
            "瓶口卡著一顆玻璃彈珠的汽水，要先把彈珠用力壓下去才能喝，是台灣人的童年回憶。",
            "Ramune-style soda sealed with a glass marble — push the marble down to open it. A Taiwanese childhood classic.") },
        { "古早味糖果", new ItemIntro(
            "柑仔店玻璃罐裡的各種古早味糖果：鳥梨糖、牛奶糖、金柑糖，一顆一兩塊錢。",
            "Old-school candies from big glass jars at a traditional Taiwanese grocery.") },
        { "麥芽餅", new ItemIntro(
            "兩片蘇打餅乾中間夾著黏黏的麥芽糖，有時候還加梅子，是很台灣的古早味零食。",
            "Two soda crackers sandwiching sticky maltose candy, sometimes with a sour plum inside.") },
        { "肉圓", new ItemIntro(
            "彰化的名產。透明 Q 彈的外皮是用地瓜粉和米漿做的，裡面包豬肉、筍丁和香菇，淋上甜辣醬。",
            "Ba-wan, from Changhua: a chewy translucent wrapper filled with pork and bamboo shoots, covered in sweet sauce.") },
        { "筒仔米糕", new ItemIntro(
            "糯米和滷肉、香菇放進小鐵筒裡蒸，上桌時倒扣在盤子上，再淋醬、撒香菜。",
            "Sticky rice steamed in small tubes with pork and mushroom, then flipped onto a plate.") },
        { "蔥肉捲", new ItemIntro(
            "豬肉片緊緊包住一束青蔥，串起來用炭火烤，刷上烤肉醬，宜蘭羅東夜市很有名。",
            "Pork slices wrapped around scallions, grilled over charcoal — famous at Luodong Night Market.") },
        { "豬血糕", new ItemIntro(
            "糯米和豬血一起蒸成黑黑的米糕，插上竹籤，沾醬後滾滿花生粉、撒香菜。外國人常覺得很特別！",
            "A rice cake made with pork blood, coated in peanut powder and cilantro — a must-try for the brave!") },
        { "珍奶襪", new ItemIntro("印著珍珠奶茶圖案的襪子。", "Socks with a bubble tea pattern.") },
        { "台灣造型襪", new ItemIntro("印著台灣地圖的襪子，很適合當紀念品。", "Socks printed with the map of Taiwan — a fun souvenir.") },
        { "牛肉麵", new ItemIntro(
            "被很多人稱為台灣的「國民美食」。紅燒湯頭燉好幾個小時，配大塊牛肉和 Q 彈的麵條。",
            "Often called Taiwan's national dish: rich braised broth, tender beef chunks and chewy noodles.") },
        { "雞蛋仔", new ItemIntro(
            "源自香港的小吃，用有很多小圓格的鐵模烤，做出一顆顆泡泡形狀的鬆餅。",
            "Egg waffles from Hong Kong: a bubbly waffle made in a special round-cell iron.") },
        { "黑輪甜不辣", new ItemIntro(
            "「黑輪」和「甜不辣」都是魚漿做的，泡在高湯裡煮，沾甜辣醬吃，有點像台式關東煮。",
            "Fish cakes and tempura simmered in broth, served with sweet chili sauce — Taiwanese oden.") },
        { "麻糬", new ItemIntro(
            "糯米搗成 QQ 的麻糬，現場剪成一口大小，沾滿花生粉或芝麻粉。",
            "Chewy rice cakes cut to order and rolled in peanut or sesame powder.") },
        { "寵物項圈", new ItemIntro("掛著小鈴鐺的寵物項圈。", "A pet collar with a little bell.") },
        { "寵物零食", new ItemIntro("給家裡毛小孩的零食。", "Treats for your furry friends.") },
        { "鍋貼", new ItemIntro(
            "長條形的煎餃，在大鐵鍋上排成一整排，底部煎出一層金黃酥脆的「冰花」。",
            "Long pan-fried dumplings with a crispy golden bottom.") },
        { "棺材板", new ItemIntro(
            "台南的特色小吃。厚片吐司炸過後挖空，裝進雞肉、海鮮濃湯，再把切下來的蓋子蓋回去，長得像一個小棺材。",
            "Coffin bread from Tainan: a fried thick toast hollowed out and filled with creamy seafood chowder.") },
        { "人像素描", new ItemIntro(
            "街頭畫家用鉛筆或炭筆，十幾分鐘就幫你畫出一張肖像。",
            "A street artist sketches your portrait in pencil or charcoal in about fifteen minutes.") },
        { "烤肉串", new ItemIntro(
            "豬肉切塊串在竹籤上，用炭火烤，刷上甜甜鹹鹹的烤肉醬。",
            "Pork skewers grilled over charcoal and brushed with sweet-savory BBQ sauce.") },
        { "花生捲冰淇淋", new ItemIntro(
            "宜蘭來的特色甜點：在薄餅皮上撒刨好的花生糖粉，放兩球芋頭或鳳梨冰淇淋，加香菜捲起來。",
            "From Yilan: shaved peanut brittle, ice cream and cilantro rolled in a thin wrapper — sweet, salty and fresh.") },
        { "東山鴨頭", new ItemIntro(
            "鴨頭、鴨翅、豆干先用中藥滷汁滷過，再下鍋油炸，外面焦香、裡面入味。",
            "Duck heads, wings and tofu braised in herbal sauce, then deep-fried.") },
        { "限定公仔", new ItemIntro("夜市限定的珍奶造型公仔。", "A night-market-exclusive bubble tea figure.") },
        { "蝦捲", new ItemIntro(
            "台南安平的名產。蝦仁、豬肉和芹菜包進豆皮，下鍋炸得酥脆，配芥末醬和醃薑。",
            "A Tainan specialty: shrimp, pork and celery wrapped in tofu skin and deep-fried.") },
        { "滷肉飯", new ItemIntro(
            "台灣人最日常的美食：剁碎的豬肉用醬油、紅蔥頭滷得香濃，淋在白飯上。",
            "Taiwan's everyday comfort food: minced pork braised in soy sauce and shallots, served over rice.") },
        { "貢丸湯", new ItemIntro(
            "新竹有名的貢丸，用豬肉搥打出來，非常有彈性，煮成清湯加芹菜。",
            "Springy pork balls from Hsinchu, served in a clear soup with celery.") },
        { "龍鬚糖", new ItemIntro(
            "傳統手工糖。一塊麥芽糖不斷地拉長、對折，拉出上萬條像頭髮一樣細的糖絲，包著花生粉。",
            "Dragon beard candy: sugar pulled and folded again and again into thousands of hair-thin strands.") },
        { "仙草粉圓冰", new ItemIntro(
            "仙草是一種植物，煮過會變成黑色的果凍，微苦帶草香，加上粉圓和剉冰很消暑。",
            "Grass jelly is made from a mint-family plant; it's black, slightly bitter and very refreshing.") },
        { "杏鮑菇", new ItemIntro("切成一段段的杏鮑菇用炭火烤，撒胡椒鹽或梅粉，口感很像在吃肉。",
            "King oyster mushrooms grilled over charcoal and dusted with seasoning — meaty and juicy.") },
        { "草編蚱蜢", new ItemIntro(
            "老師傅用一片片椰子葉或棕櫚葉，幾分鐘就編出一隻栩栩如生的蚱蜢。",
            "A craftsman folds and weaves palm leaves into a lifelike grasshopper in minutes.") },
        { "石頭烤地瓜", new ItemIntro(
            "地瓜埋在大鍋裡燒熱的小石頭中，慢慢悶烤，烤到流出糖蜜、又香又甜。",
            "Sweet potatoes slowly baked buried in hot pebbles until caramelized and sweet.") },
        { "茶香皂", new ItemIntro("加了台灣茶葉的手工香皂，有淡淡的茶香。", "Handmade soap with Taiwanese tea leaves.") },
        { "花香皂", new ItemIntro("玫瑰和桂花香味的手工香皂。", "Handmade soap scented with rose and osmanthus.") },
        { "青蛙下蛋", new ItemIntro(
            "其實就是粉圓加糖水！因為粉圓看起來很像青蛙卵，所以叫這個好笑的名字。",
            "It's tapioca pearls in syrup — named 'frog eggs' because that's what the pearls look like!") },
        { "捏麵人", new ItemIntro(
            "傳統民俗技藝。老師傅用彩色的麵團，捏、搓、壓，幾分鐘就做出生肖或卡通人物。",
            "A traditional folk art: colorful dough shaped into animals and characters by hand.") },
        { "畫糖人", new ItemIntro(
            "用勺子舀起熱熱的麥芽糖，在石板上直接「畫」出龍、鳳、蝴蝶，冷卻後就能拿起來吃。",
            "Sugar painting: hot syrup is 'drawn' onto a stone slab into dragons and butterflies, then hardens.") },
    };
}
