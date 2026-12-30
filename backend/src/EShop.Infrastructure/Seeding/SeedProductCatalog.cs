using EShop.Domain.Catalog;

namespace EShop.Infrastructure.Seeding;

internal static class SeedProductCatalog
{
    internal static Product[] BuildAll()
    {
        List<Product> products = [];

        products.AddRange(BuildKitchenProducts());
        products.AddRange(BuildLivingAndStorageProducts());
        products.AddRange(BuildDeskAndAromaProducts());

        return [.. products];
    }

    private static Product[] BuildKitchenProducts()
    {
        Product cup = Product.Create(
            "matte-ceramic-cup", "霧面粗陶無柄杯", "Matte Ceramic Cup",
            "手感窯變細緻釉面，適合晨間手沖與煎茶。", "Hand-glazed matte stoneware crafted for quiet mornings.",
            "嚴選低鐵粗陶土高溫燒製，杯底保留溫潤素燒胚體質感，握感沉穩不燙手。",
            "High-fired speckled stoneware with an unglazed raw clay foot that brings natural tactile warmth to every pour.",
            "粗陶土 / 容量 260ml / 直徑 8.2 × 高 8.5 cm", "Stoneware / 260ml / Ø8.2 × H8.5 cm",
            "kitchen", 380m, "/images/products/ceramic-cup.jpg", true, true);

        cup.AddVariant("CUP-OAT-260", "燕麥白 260ml", "Oat White 260ml", "#E8E3D9", 380m, 42);
        cup.AddVariant("CUP-ASH-260", "石灰色 260ml", "Warm Ash 260ml", "#B8B2A7", 380m, 26);

        Product pitcher = Product.Create(
            "clear-glass-pitcher", "耐熱硼矽玻璃冷水壺", "Clear Glass Pitcher",
            "極簡輕量壺身與俐落壺嘴，冷泡茶與日常飲水皆宜。", "Minimal borosilicate glass carafe with crisp drip-free spout.",
            "採用高透明度耐熱硼矽玻璃吹製，耐溫差達 120°C，可直接沖泡熱茶或置於冰箱冷藏。",
            "Mouth-blown heat-resistant borosilicate glass designed for clean pouring and effortless everyday hydration.",
            "耐熱硼矽玻璃 / 容量 1,000ml", "Borosilicate Glass / 1,000ml",
            "kitchen", 620m, "/images/products/glass-pitcher.jpg", true, true);

        pitcher.AddVariant("GLS-CLR-1000", "透明 1000ml", "Clear 1000ml", "#E5E7EB", 620m, 35);

        Product tray = Product.Create(
            "pale-wooden-serving-tray", "天然白橡木長方托盤", "Pale Wooden Serving Tray",
            "俐落斜角收邊，輕鬆端取茶具或收納桌面小物。", "Mitered Japanese white oak tray with fine matte lacquer finish.",
            "選用北國白橡木直紋實木拼板，表面施以低光澤防潑水塗層，日常擦拭即可常保潔淨。",
            "Crafted from straight-grain white oak with cleanly mitered corners and a subtle water-resistant matte finish.",
            "天然白橡木 / 36 × 25 × 2.2 cm", "Natural White Oak / 36 × 25 × 2.2 cm",
            "kitchen", 980m, "/images/products/oak-tray.jpg", true, true);

        tray.AddVariant("TRY-OAK-M", "中款 36×25cm", "Medium 36×25cm", "#D6C0A2", 980m, 28);
        tray.AddVariant("TRY-OAK-L", "大款 42×30cm", "Large 42×30cm", "#C8AE8C", 1250m, 14);

        return [cup, pitcher, tray];
    }

    private static Product[] BuildLivingAndStorageProducts()
    {
        Product linenThrow = Product.Create(
            "folded-linen-throw-blanket", "未漂白亞麻蓋毯", "Folded Linen Throw Blanket",
            "法國亞麻水洗加工，透氣輕盈且越洗越柔軟。", "Stone-washed unbleached French flax linen for year-round comfort.",
            "保留天然亞麻原色，不經螢光漂白，織紋立體透氣，適合沙發休憩或冷氣房輕披。",
            "Woven from unbleached European flax with a relaxed drape that softens gracefully with every wash.",
            "100% 天然亞麻 / 140 × 200 cm", "100% Unbleached Flax Linen / 140 × 200 cm",
            "living", 1850m, "/images/products/linen-throw.jpg", true, true);

        linenThrow.AddVariant("LIN-NAT-140", "原色亞麻 140×200", "Natural Flax", "#DDD5C7", 1850m, 18);
        linenThrow.AddVariant("LIN-STN-140", "暖石米 140×200", "Warm Stone", "#C7BEB0", 1850m, 12);

        Product towel = Product.Create(
            "organic-cotton-towel-set", "無漂白有機棉浴巾組", "Organic Cotton Towel Set",
            "今治工法蓬鬆毛圈織法，親膚瞬吸且不易掉絮。", "Imabari-inspired organic cotton bath towels in unbleached ivory.",
            "採用無農藥栽種長絨有機棉，呈現天然棉花胚布柔和色澤，兩入組滿足日常替換。",
            "Loomed from long-staple organic cotton without optical brighteners for plush absorbency.",
            "100% 有機棉 / 60 × 120 cm（2 入組）", "100% Organic Cotton / 60 × 120 cm (Set of 2)",
            "living", 750m, "/images/products/cotton-towel.jpg", true, true);

        towel.AddVariant("TWL-IVR-2P", "原棉米白 2入", "Unbleached Ivory (2pc)", "#EFECE4", 750m, 40);
        towel.AddVariant("TWL-GRG-2P", "柔霧麻灰 2入", "Soft Greige (2pc)", "#D0CBC2", 750m, 19);

        Product storage = Product.Create(
            "modular-wood-pp-storage", "白橡木霧面模組收納盒", "Modular Wood & PP Storage",
            "白橡木外框搭配霧面抽屜，堆疊整齊不凌亂。", "Pale oak frame paired with translucent frosted polypropylene drawers.",
            "依循標準 18cm 模組尺規設計，可自由堆疊擴充，妥善安放文具、保養品與日常小物。",
            "Engineered to modular proportions so drawers stack cleanly across desks, shelves, and vanity counters.",
            "天然白橡木、霧面聚丙烯 / 26 × 18 × 17.5 cm", "White Oak & Frosted PP / 26 × 18 × 17.5 cm",
            "storage", 1200m, "/images/products/modular-storage.jpg", true, true);

        storage.AddVariant("STO-OAK-3DR", "三抽模組組", "3-Drawer Set", "#D4BE9E", 1200m, 24);
        storage.AddVariant("STO-OAK-2DR", "雙抽寬版", "2-Drawer Wide", "#E2D5C1", 980m, 16);

        return [linenThrow, towel, storage];
    }

    private static Product[] BuildDeskAndAromaProducts()
    {
        Product lamp = Product.Create(
            "brushed-aluminum-desk-lamp", "霧面鋁合金關節檯燈", "Brushed Aluminum Desk Lamp",
            "俐落建築比例與無段調光，還原自然日光顯色。", "Architectural brushed aluminum lamp with stepless warm dimming.",
            "陽極霧面鋁合金支架搭配高演色性 LED 光源（Ra 95），長時間閱讀書寫依然柔和護眼。",
            "Anodized brushed aluminum arm with precision hinge and high-CRI flicker-free warm illumination.",
            "陽極鋁合金 / 4000K 自然暖白光 / USB-C 供電", "Anodized Aluminum / 4000K CRI 95",
            "desk", 2450m, "/images/products/desk-lamp.jpg", true, true);

        lamp.AddVariant("LMP-SLV-01", "霧面銀鋁", "Brushed Silver", "#C7C9CC", 2450m, 9);
        lamp.AddVariant("LMP-CHR-01", "暖墨灰", "Warm Graphite", "#5B5956", 2550m, 6);

        Product diffuser = Product.Create(
            "amber-reed-diffuser", "琥珀玻璃檜木擴香瓶", "Amber Reed Diffuser",
            "日本吉野檜木與雪松天然精油，沉靜空間氣息。", "Botanical Hinoki and cedarwood oil in apothecary amber glass.",
            "嚴選天然植物萃取精油調和木質調香氛，搭配天然藤枝穩定擴香約 8 至 10 週。",
            "Formulated with Japanese Hinoki cypress and Atlas cedar oils in UV-protective amber glass for 8–10 weeks of gentle scent.",
            "琥珀玻璃瓶、天然藤枝 / 180ml", "Amber Glass & Rattan Reeds / 180ml",
            "aroma", 890m, "/images/products/reed-diffuser.jpg", true, true);

        diffuser.AddVariant("ARM-HNK-180", "吉野檜木 180ml", "Hinoki Cedar 180ml", "#8A5A32", 890m, 30);
        diffuser.AddVariant("ARM-BER-180", "白茶佛手柑 180ml", "White Tea & Bergamot", "#C5B293", 890m, 22);

        return [lamp, diffuser];
    }
}
