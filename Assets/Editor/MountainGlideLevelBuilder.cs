// Mountain Glide - Level 1 builder.  Put this file in: Assets/Editor/
// Then use the menu:  Mountain Glide > Build Level 1
#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.U2D;

public static class MountainGlideLevelBuilder
{
    static Vector3 V(float x, float y, float slope) => new Vector3(x, y, slope);
    const float SurfaceOffset = -0.1f;   // makes the collider match the visible snow

    static readonly Vector3[][] Ground = {
        new[]{ V(-22f,2f,0f), V(0f,0f,-0.05f), V(14f,-1.2f,-0.15f), V(30f,-7f,-0.4f), V(45f,-12f,-0.15f), V(55f,-12.5f,0f), V(65f,-16f,-0.35f), V(78f,-17.5f,0f), V(88f,-21f,-0.35f), V(99f,-24.8f,-0.1f), V(108f,-23.8f,0.45f) },
        new[]{ V(115f,-27f,-0.3f), V(128f,-32.5f,-0.45f), V(142f,-36f,-0.1f), V(152f,-35f,0.1f), V(162f,-37f,-0.25f), V(175f,-40f,-0.1f), V(185f,-40f,0f) },
        new[]{ V(192f,-40f,0f), V(200f,-40.5f,-0.15f), V(215f,-47f,-0.5f), V(232f,-55.5f,-0.4f), V(246f,-59f,-0.05f), V(256f,-57f,0.5f) },
        new[]{ V(267f,-61f,-0.35f), V(282f,-67.5f,-0.45f), V(298f,-72f,-0.1f), V(308f,-70.8f,0.15f), V(320f,-74f,-0.35f), V(336f,-81f,-0.35f), V(348f,-82f,0.35f) },
        new[]{ V(355f,-85f,-0.3f), V(370f,-89f,-0.15f), V(385f,-90f,0f), V(422f,-90f,0f) },
    };
    static readonly Vector3[] Shelf = new[]{ V(212f,-41.5f,-0.3f), V(224f,-46.5f,-0.45f), V(236f,-52f,-0.35f) };
    static readonly float[,] Gaps = { {108f,115f}, {185f,192f}, {256f,267f}, {348f,355f} };
    const float RiderX = 3f, RiderY = 0.96f, RiderRot = -3.3f;
    static readonly Vector2[] Views = { new Vector2(8f, 0.99f), new Vector2(50f, -10.94f), new Vector2(110f, -23.21f), new Vector2(152f, -33.50f), new Vector2(188f, -38.50f), new Vector2(230f, -53.15f), new Vector2(262f, -57.68f), new Vector2(300f, -70.55f), new Vector2(351f, -81.79f), new Vector2(392f, -88.50f) };
    const string Data = @"
S|Scenery|Props_Falls|111.5|-36.5|1.94|0|-8|1,1,1,1|0|0
S|Chasm|Props_Ice|108.8|-37.73|0.84|-10.32|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|110.15|-37.89|0.78|0.06|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|111.5|-37.64|0.62|4.68|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|112.85|-37.53|0.7|-4.65|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|114.2|-37.64|0.69|-10.36|5|0.6,0.8,1,1|0|0
S|Scenery|Props_Flag|105|-24.87|0.85|0|-2|1,1,1,1|0|0
S|Chasm|Props_Ice|185.8|-50.19|0.95|5.12|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|187.15|-50.88|0.88|10.51|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|188.5|-50.6|0.63|-6.64|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|189.85|-50.72|0.88|-7.28|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|191.2|-50.84|0.69|3.95|5|0.6,0.8,1,1|0|0
S|Scenery|Props_Flag|182|-40.21|0.85|0|-2|1,1,1,1|0|0
S|Scenery|Props_Falls|261.5|-70.5|3.06|0|-8|1,1,1,1|0|0
S|Chasm|Props_Ice|256.8|-71.79|0.78|6.55|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|259.15|-71.29|0.92|-6.34|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|261.5|-71.56|0.69|1.92|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|263.85|-71.55|0.61|2.32|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|266.2|-71.36|0.83|8.95|5|0.6,0.8,1,1|0|0
S|Scenery|Props_Flag|253|-58.35|0.85|0|-2|1,1,1,1|0|0
S|Scenery|Props_Falls|351.5|-94.5|1.94|0|-8|1,1,1,1|0|0
S|Chasm|Props_Ice|348.8|-95.67|0.73|11.55|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|350.15|-95.45|0.62|-2.33|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|351.5|-95.42|0.62|-3.76|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|352.85|-95.37|0.95|2.18|5|0.6,0.8,1,1|0|0
S|Chasm|Props_Ice|354.2|-95.2|0.79|-2.57|5|0.6,0.8,1,1|0|0
S|Scenery|Props_Flag|345|-82.78|0.85|0|-2|1,1,1,1|0|0
S|Scenery|Props_Pine|-18|1.4|1.1|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|-16.86|1.32|0.98|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|-1.3|-0.37|1.52|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|-0.14|-0.44|0.92|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|1.81|-0.54|1.13|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Shrub|-3.3|0.04|0.51|-5.38|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|10.93|-1.25|1.14|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|12.1|-1.39|0.83|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Shrub|8.93|-0.79|0.42|-5.5|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|21.6|-3.89|1.23|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|22.79|-4.38|0.81|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Shrub|19.6|-2.88|0.52|-19.5|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|33.33|-8.8|1.33|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|34.56|-9.29|0.89|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|48.8|-12.83|1.19|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|50.15|-12.89|0.78|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|61.51|-14.95|1.21|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|63.18|-15.72|0.75|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|64.25|-16.17|1.35|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|66.56|-16.93|0.86|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Shrub|59.51|-13.8|0.56|-23.03|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|74.93|-17.93|1.19|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|76.59|-17.95|0.94|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|87.07|-21.1|1.35|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|88.37|-21.58|0.7|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|89|-21.82|1.44|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Shrub|85.07|-19.96|0.49|-24.87|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|100.49|-25.37|1.23|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|101.59|-25.42|0.74|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|102.49|-25.42|1.44|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Shrub|98.49|-24.93|0.53|-7.38|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|128.06|-32.98|1.42|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|129.34|-33.52|0.93|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|130.11|-33.82|1.29|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|143.27|-36.52|1.45|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|144.25|-36.49|0.74|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|146.45|-36.28|1.53|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|146.25|-36.31|0.74|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Shrub|141.27|-36.12|0.46|-6.08|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|158.72|-36.5|1.18|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|159.63|-36.78|0.86|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|161.97|-37.44|1.12|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Shrub|156.72|-35.69|0.55|-14.07|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|172.86|-40.16|1.18|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|174.1|-40.34|0.71|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|175.74|-40.51|1.06|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|176.99|-40.58|0.87|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Shrub|170.86|-39.51|0.6|-12.79|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|203.63|-41.89|1.11|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|204.82|-42.34|0.83|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|206.89|-43.25|1.26|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|214.27|-47.08|1.4|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|215.51|-47.71|0.84|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|217.31|-48.63|1.44|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|229.15|-54.72|1.21|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|230.79|-55.45|0.87|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|240.72|-58.73|1.17|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|241.71|-58.93|0.94|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|243.47|-59.21|1.46|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Shrub|238.72|-57.99|0.44|-15.28|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|253.11|-58.61|1.13|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|280.52|-67.28|1.33|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|281.56|-67.75|1|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|292.09|-71.44|1.24|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|293.15|-71.68|0.97|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|293.97|-71.85|1.16|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|304.88|-71.82|1.45|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|306.11|-71.58|0.82|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Shrub|302.88|-71.93|0.5|9.03|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|320.3|-74.56|1.3|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|321.94|-75.19|0.86|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|322.13|-75.26|1.37|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Shrub|318.3|-73.56|0.56|-21.97|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|330.95|-79.35|1.16|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|331.98|-79.82|0.77|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|333.71|-80.57|1.4|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|334.52|-80.89|0.83|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Shrub|328.95|-78.16|0.42|-25.67|-3|1,1,1,1|0|0
S|Scenery|Props_Pine|363.23|-87.94|1.4|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|364.5|-88.28|0.86|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|366.36|-88.75|1.45|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|367.37|-88.97|0.74|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Pine|374.38|-89.98|1.49|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|375.37|-90.07|0.89|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|376.19|-90.14|1.12|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|379.19|-90.32|0.93|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|387.25|-90.45|1.03|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|388.18|-90.45|0.84|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|389.32|-90.45|1.32|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|398.12|-90.45|1.3|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|399.16|-90.45|0.82|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|400.76|-90.45|1.07|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|414.64|-90.45|1.13|0|-10|0.93,0.9,1,1|1|0
S|Scenery|Props_Pine|416.27|-90.45|0.84|0|-14|0.55,0.55,0.82,1|1|0
S|Scenery|Props_Pine|417.49|-90.45|1.16|0|-10|0.93,0.9,1,1|0|0
S|Scenery|Props_Pine|417.65|-90.45|0.98|0|-14|0.55,0.55,0.82,1|0|0
S|Scenery|Props_Cabin|-4|-0.04|1.9|0|-5|1,1,1,1|0|0
S|Scenery|Glow|-4|2.59|4.94|0|-4|1,0.65,0.25,0.4|0|0
S|Scenery|Props_Cabin|408|-90.35|2.2|0|-5|1,1,1,1|0|0
S|Scenery|Glow|408|-87.36|5.72|0|-4|1,0.65,0.25,0.4|0|0
S|Scenery|Props_Cabin|418|-90.35|1.5|0|-5|1,1,1,1|0|0
S|Scenery|Glow|418|-88.2|3.9|0|-4|1,0.65,0.25,0.4|0|0
S|Scenery|Props_Flag|0|-0.15|0.95|0|-2|1,1,1,1|0|0
S|Scenery|Props_Flag|7.5|-0.62|0.95|0|-2|1,1,1,1|0|0
S|Scenery|Props_Flag|120|-29|0.95|0|-2|1,1,1,1|0|0
S|Scenery|Props_Flag|196|-40.25|0.95|0|-2|1,1,1,1|0|0
S|Scenery|Props_Flag|272|-63.11|0.95|0|-2|1,1,1,1|0|0
S|Scenery|Props_Flag|364|-87.85|0.95|0|-2|1,1,1,1|0|0
S|Scenery|Props_Flag|388|-90.15|0.95|0|-2|1,1,1,1|0|0
S|Scenery|Props_Flag|403|-90.15|0.95|0|-2|1,1,1,1|0|0
S|Finish|Props_Finish|396|-90.3|2.3|0|4|1,1,1,1|0|0
S|Bridge|Props_Bridge|188.5|-42.33|2.5|0|4|1,1,1,1|0|0
S|Obstacles|Props_Rock|28|-6.32|0.45|-23.27|7|1,1,1,1|0|1
S|Obstacles|Props_Rock|50|-12.59|0.45|-2.43|7|1,1,1,1|0|1
S|Obstacles|Props_Ice|72|-17.51|0.5|-4.3|7|1,1,1,1|0|1
S|Obstacles|Props_Rock|137|-35.44|0.52|-10.57|7|1,1,1,1|0|1
S|Obstacles|Props_Ice|157|-35.71|0.48|-14.07|7|1,1,1,1|0|1
S|Obstacles|Props_Rock|172|-39.7|0.58|-10.75|7|1,1,1,1|0|1
S|Obstacles|Props_Rock|228|-53.88|0.62|-25.32|7|1,1,1,1|0|1
S|Obstacles|Props_Ice|238|-57.74|0.46|-16.38|7|1,1,1,1|0|1
S|Obstacles|Props_Ice|290|-70.6|0.52|-16.45|7|1,1,1,1|0|1
S|Obstacles|Props_Rock|314|-71.8|0.58|-18.42|7|1,1,1,1|0|1
S|Obstacles|Props_Ice|330|-78.61|0.55|-25.48|7|1,1,1,1|0|1
S|Obstacles|Props_Rock|374|-89.65|0.5|-5.58|7|1,1,1,1|0|1
S|Glows|Glow|6|0.95|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|6|0.95|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|7.8|1.9|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|7.8|1.9|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|9.6|2.27|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|9.6|2.27|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|11.4|2.06|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|11.4|2.06|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|13.2|1.28|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|13.2|1.28|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|15|-0.07|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|15|-0.07|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|18|-0.84|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|18|-0.84|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|20.2|-1.6|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|20.2|-1.6|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|22.4|-2.47|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|22.4|-2.47|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|24.6|-3.4|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|24.6|-3.4|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|58|-11.74|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|58|-11.74|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|60.2|-12.6|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|60.2|-12.6|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|62.4|-13.61|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|62.4|-13.61|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|64.6|-14.55|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|64.6|-14.55|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|130|-32.03|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|130|-32.03|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|132.2|-32.79|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|132.2|-32.79|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|134.4|-33.41|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|134.4|-33.41|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|136.6|-33.91|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|136.6|-33.91|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|204|-40.28|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|204|-40.28|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|206.2|-41.19|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|206.2|-41.19|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|208.4|-42.24|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|208.4|-42.24|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|210.6|-43.39|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|210.6|-43.39|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|276|-63.44|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|276|-63.44|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|278.2|-64.46|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|278.2|-64.46|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|280.4|-65.47|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|280.4|-65.47|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|282.6|-66.46|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|282.6|-66.46|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|304|-70.23|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|304|-70.23|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|306.2|-69.81|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|306.2|-69.81|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|308.4|-69.46|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|308.4|-69.46|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|310.6|-69.5|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|310.6|-69.5|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|366|-86.91|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|366|-86.91|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|368.2|-87.39|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|368.2|-87.39|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|370.4|-87.76|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|370.4|-87.76|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|372.6|-88.05|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|372.6|-88.05|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|26.2|-3.09|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|26.2|-3.09|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|28|-3.07|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|28|-3.07|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|29.8|-4.62|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|29.8|-4.62|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|70.2|-14.88|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|70.2|-14.88|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|72|-14.26|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|72|-14.26|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|73.8|-15.15|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|73.8|-15.15|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|135.2|-32.61|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|135.2|-32.61|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|137|-32.19|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|137|-32.19|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|138.8|-33.3|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|138.8|-33.3|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|312.2|-68.81|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|312.2|-68.81|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|314|-68.55|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|314|-68.55|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|315.8|-70.04|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|315.8|-70.04|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|106|-23.2|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|106|-23.2|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|109|-21.84|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|109|-21.84|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|112|-21.97|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|112|-21.97|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|115|-23.6|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|115|-23.6|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|118|-26.74|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|118|-26.74|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|254|-56.56|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|254|-56.56|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|256.67|-55.05|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|256.67|-55.05|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|259.33|-54.43|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|259.33|-54.43|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|262|-54.7|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|262|-54.7|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|264.67|-55.85|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|264.67|-55.85|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|267.33|-57.9|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|267.33|-57.9|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|270|-60.83|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|270|-60.83|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|347|-81|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|347|-81|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|350.33|-79.88|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|350.33|-79.88|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|353.67|-80.98|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|353.67|-80.98|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|357|-84.31|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|357|-84.31|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|185.5|-38.7|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|185.5|-38.7|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|187|-38.7|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|187|-38.7|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|188.5|-38.7|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|188.5|-38.7|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|190|-38.7|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|190|-38.7|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|191.5|-38.7|0.85|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|191.5|-38.7|0.9|0|8|1,1,1,1|0|2
S|Glows|Glow|214|-40.86|1|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|214|-40.86|1.05|0|8|1,1,1,1|0|2
S|Glows|Glow|218|-42.48|1|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|218|-42.48|1.05|0|8|1,1,1,1|0|2
S|Glows|Glow|222|-44.29|1|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|222|-44.29|1.05|0|8|1,1,1,1|0|2
S|Glows|Glow|226|-46.14|1|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|226|-46.14|1.05|0|8|1,1,1,1|0|2
S|Glows|Glow|230|-48.1|1|0|7|0.3,1,1,0.55|0|0
S|Collectibles|Tokens_Crystal|230|-48.1|1.05|0|8|1,1,1,1|0|2
S|Glows|Glow|234|-48.53|1.14|0|7|1,0.85,0.2,0.55|0|0
S|Collectibles|Tokens_Double|234|-48.53|1.2|0|8|1,1,1,1|0|2
S|Glows|Glow|96|-22.75|1.14|0|7|1,0.55,0.1,0.55|0|0
S|Collectibles|Tokens_Boost|96|-22.75|1.2|0|8|1,1,1,1|0|2
S|Glows|Glow|17|1.75|1.14|0|7|1,0.55,0.1,0.55|0|0
S|Collectibles|Tokens_Boost|17|1.75|1.2|0|8|1,1,1,1|0|2
S|Glows|Glow|249|-57.55|1.14|0|7|1,0.55,0.1,0.55|0|0
S|Collectibles|Tokens_Boost|249|-57.55|1.2|0|8|1,1,1,1|0|2
S|Glows|Glow|152|-31.7|1.14|0|7|0.3,0.6,1,0.55|0|0
S|Collectibles|Tokens_Shield|152|-31.7|1.2|0|8|1,1,1,1|0|2
S|Glows|Glow|244|-56.23|1.14|0|7|0.4,1,0.4,0.55|0|0
S|Collectibles|Tokens_Wings|244|-56.23|1.2|0|8|1,1,1,1|0|2
S|Glows|Glow|284|-66.06|1.14|0|7|1,0.3,0.25,0.55|0|0
S|Collectibles|Tokens_Magnet|284|-66.06|1.2|0|8|1,1,1,1|0|2
S|Glows|Glow|340|-80.79|1.14|0|7|1,0.55,0.1,0.55|0|0
S|Collectibles|Tokens_Boost|340|-80.79|1.2|0|8|1,1,1,1|0|2
S|Cliffs|Props_Rock|107|-28.1|0.85|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|106.8|-31.2|1.05|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|106.6|-34.6|1.25|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|116|-31.3|0.85|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|116.2|-34.4|1.05|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|116.4|-37.8|1.25|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|184|-44.3|0.85|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|183.8|-47.4|1.05|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|183.6|-50.8|1.25|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|193|-44.3|0.85|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|193.2|-47.4|1.05|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|193.4|-50.8|1.25|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|255|-61.3|0.85|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|254.8|-64.4|1.05|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|254.6|-67.8|1.25|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|268|-65.3|0.85|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|268.2|-68.4|1.05|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|268.4|-71.8|1.25|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|347|-86.3|0.85|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|346.8|-89.4|1.05|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|346.6|-92.8|1.25|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|356|-89.3|0.85|0|2|1,1,1,1|1|0
S|Cliffs|Props_Rock|356.2|-92.4|1.05|0|2|1,1,1,1|0|0
S|Cliffs|Props_Rock|356.4|-95.8|1.25|0|2|1,1,1,1|1|0
";

    [MenuItem("Mountain Glide/Build Level 1")]
    public static void Build()
    {
        var profile = Find<SpriteShape>("Frost", ".asset");
        if (profile == null || Sprites("Props").Length == 0)
        {
            EditorUtility.DisplayDialog("Mountain Glide",
                "Import the Art folder (with its .meta files) and install the '2D Sprite Shape' package first.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // Load again: opening a new scene can unload the asset loaded above.
        profile = Find<SpriteShape>("Frost", ".asset");

        var level = new GameObject("Level_01").transform;
        var terrain = Child(level, "Terrain");

        for (int i = 0; i < Ground.Length; i++)
            Shape(terrain, "Slope_" + (i + 1), profile, Ground[i], 30f, false);
        Shape(terrain, "Shortcut_Shelf (one-way)", profile, Shelf, 1.3f, true);

        var assets = Sprites("Props").Concat(Sprites("Tokens")).Concat(Sprites("Riders")).ToList();
        assets.Add(SaveSprite("Glow", GlowTexture(), 64f, 0f));
        var mat = SaveMaterial("Vertex", null);
        BuildDrawing(level, assets, mat);

        // Bridge deck collider
        var bridge = new GameObject("Bridge_Collider").AddComponent<EdgeCollider2D>();
        bridge.transform.SetParent(level);
        bridge.points = new[] { new Vector2(184.8f, -40.1f), new Vector2(192.2f, -40.1f) };

        var zones = Child(level, "DeathZones");
        for (int i = 0; i < Gaps.GetLength(0); i++)
        {
            float a = Gaps[i, 0], b = Gaps[i, 1];
            float y = Mathf.Min(Ground[i][Ground[i].Length - 1].y, Ground[i + 1][0].y) - 10f;
            Trigger(zones, "DeathZone_" + (i + 1), new Vector2((a + b) / 2, y), new Vector2(b - a, 3f));
        }
        Trigger(level, "FinishTrigger", new Vector2(396f, -86f), new Vector2(1f, 9f)).tag = "Finish";

        // Rider (placeholder until the gameplay scripts)
        var rider = Make(level, "Player_Laleh", assets.First(s => s.name == "Riders_Laleh"), RiderX, RiderY, 1.4f, 10);
        rider.transform.rotation = Quaternion.Euler(0, 0, RiderRot);
        rider.tag = "Player";

        var cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.orthographic = true; cam.orthographicSize = 6.2f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.65f, 0.85f);
        cam.transform.position = new Vector3(Views[0].x, Views[0].y, -10f);
        cam.gameObject.AddComponent<AudioListener>();
        var sky = Find<Sprite>("Pines", ".png");
        if (sky != null)
            Make(cam.transform, "Sky_Background", sky, 0, 0, 1f, -100).transform.localPosition = new Vector3(0, 0, 20);

        var flake = SaveMaterial("Snow", AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd"));
        Snow(cam.transform, flake);
        Spray(rider.transform, flake);
        BuildHud(cam);
        AddGlobalLight();

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level_01.unity");
        Selection.activeTransform = level;
        Debug.Log("Mountain Glide: Level 1 built.");
    }

    static int viewIndex;

    // Jumps the camera through the level so you can check every section in the Game view.
    [MenuItem("Mountain Glide/Next Camera View %#n")]
    static void NextView()
    {
        var cam = Camera.main;
        if (cam == null) return;
        viewIndex = (viewIndex + 1) % Views.Length;
        Undo.RecordObject(cam.transform, "Camera view");
        cam.transform.position = new Vector3(Views[viewIndex].x, Views[viewIndex].y, -10f);
        EditorSceneManager.MarkSceneDirty(cam.gameObject.scene);
    }

    // Reads the drawing data: S = sprite, R = colour ribbon (ice depth, forests, cliffs, icicles, mist)
    static void BuildDrawing(Transform level, System.Collections.Generic.List<Sprite> assets, Material mat)
    {
        var meshes = new System.Collections.Generic.SortedDictionary<int,
            (System.Collections.Generic.List<Vector3> v, System.Collections.Generic.List<Color> c, System.Collections.Generic.List<int> t)>();

        foreach (var line in Data.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var f = line.Split('|');
            if (f[0] == "S")
            {
                var parent = level.Find(f[1]) ?? Child(level, f[1]);
                var sr = Make(parent, f[2], assets.First(s => s.name == f[2]), N(f[3]), N(f[4]), N(f[5]), int.Parse(f[7]));
                sr.transform.rotation = Quaternion.Euler(0, 0, N(f[6]));
                sr.color = Rgba(f[8]);
                sr.flipX = f[9] == "1";
                if (f[10] == "1")
                {
                    var c = sr.gameObject.AddComponent<CircleCollider2D>();
                    c.radius = 1f; c.offset = new Vector2(0, 1.1f);
                }
                else if (f[10] == "2")
                {
                    var c = sr.gameObject.AddComponent<CircleCollider2D>();
                    c.radius = 0.5f; c.isTrigger = true;
                }
                continue;
            }

            int order = int.Parse(f[1]);
            if (!meshes.TryGetValue(order, out var m))
                meshes[order] = m = (new System.Collections.Generic.List<Vector3>(),
                    new System.Collections.Generic.List<Color>(), new System.Collections.Generic.List<int>());
            Color top = Rgba(f[2]), bottom = Rgba(f[3]);
            var points = f[4].Split(';');
            for (int i = 0; i < points.Length; i++)
            {
                var p = points[i].Split(',');
                m.v.Add(new Vector3(N(p[0]), N(p[1]))); m.c.Add(top);
                m.v.Add(new Vector3(N(p[0]), N(p[2]))); m.c.Add(bottom);
                if (i == 0) continue;
                int k = m.v.Count - 4;
                m.t.AddRange(new[] { k, k + 2, k + 1, k + 1, k + 2, k + 3 });
            }
        }

        var holder = Child(level, "Scenery_Meshes");
        foreach (var pair in meshes)
        {
            var mesh = new Mesh { name = "Layer_" + pair.Key, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(pair.Value.v);
            mesh.SetColors(pair.Value.c);
            mesh.SetUVs(0, new Vector2[pair.Value.v.Count]);
            mesh.SetTriangles(pair.Value.t, 0);
            mesh.RecalculateBounds();
            var go = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(holder);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat; r.sortingOrder = pair.Key;
        }
    }

    static float N(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);

    static Color Rgba(string s)
    {
        var p = s.Split(',');
        return new Color(N(p[0]), N(p[1]), N(p[2]), N(p[3]));
    }

    const string Folder = "Assets/MountainGlideGenerated";

    static Material SaveMaterial(string name, Texture2D tex)
    {
        Directory.CreateDirectory(Folder);
        AssetDatabase.Refresh();
        string path = Folder + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null) return mat;
        mat = new Material(Shader.Find("Sprites/Default"));
        if (tex != null) mat.mainTexture = tex;
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static Sprite SaveSprite(string name, Texture2D tex, float ppu, float border)
    {
        Directory.CreateDirectory(Folder);
        string path = Folder + "/" + name + ".png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = ppu;
        imp.spriteBorder = Vector4.one * border;
        imp.alphaIsTransparency = true;
        imp.mipmapEnabled = false;
        imp.SaveAndReimport();
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        sprite.name = name;
        return sprite;
    }

    static Texture2D GlowTexture()
    {
        var t = new Texture2D(128, 128, TextureFormat.RGBA32, false);
        for (int x = 0; x < 128; x++)
            for (int y = 0; y < 128; y++)
            {
                float a = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(x, y), new Vector2(64, 64)) / 64f);
                t.SetPixel(x, y, new Color(1, 1, 1, a * a));
            }
        return t;
    }

    static Texture2D RoundTexture()
    {
        var t = new Texture2D(72, 72, TextureFormat.RGBA32, false);
        for (int x = 0; x < 72; x++)
            for (int y = 0; y < 72; y++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                var near = new Vector2(Mathf.Clamp(px, 34, 38), Mathf.Clamp(py, 34, 38));
                t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(34.5f - Vector2.Distance(new Vector2(px, py), near))));
            }
        return t;
    }

    static void BuildHud(Camera cam)
    {
        var canvas = new GameObject("HUD", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var round = SaveSprite("Round", RoundTexture(), 100f, 35f);
        var font = Find<Font>("Jost_700Bold", ".ttf");
        var icons = Sprites("Tokens");
        var face = Sprites("Portraits").First(s => s.name == "Portraits_Laleh");
        var navy = new Color(0.05f, 0.09f, 0.2f, 0.82f);
        var root = canvas.transform;

        Panel(root, "PlayerCard", round, 30, 30, 440, 130, navy);
        Panel(root, "Portrait", face, 40, 35, 120, 120, Color.white);
        Label(root, "Name", "LALEH", font, 44, 180, 48, 280, 56, Color.white);
        Label(root, "Level", "LEVEL 1  •  PINE PEAK", font, 22, 180, 106, 280, 32, new Color(1f, 0.75f, 0.35f));

        Panel(root, "ProgressCard", round, 610, 40, 700, 72, navy);
        Label(root, "Percent", "0%", font, 20, 625, 62, 45, 28, Color.white);
        Panel(root, "Track", round, 680, 70, 560, 12, new Color(1, 1, 1, 0.25f));
        Panel(root, "Fill", round, 680, 70, 30, 12, new Color(1f, 0.6f, 0.16f));
        Panel(root, "Marker", icons.First(s => s.name == "Tokens_Boost"), 690, 55, 42, 42, Color.white);
        Panel(root, "Goal", icons.First(s => s.name == "Tokens_Crystal"), 1250, 55, 42, 42, Color.white);

        Panel(root, "CrystalCard", round, 1570, 30, 320, 100, navy);
        Panel(root, "CrystalIcon", icons.First(s => s.name == "Tokens_Crystal"), 1590, 40, 80, 80, Color.white);
        Label(root, "CrystalCount", "000", font, 52, 1700, 46, 170, 68, Color.white);
    }

    // x/y are measured from the top-left corner of a 1920x1080 screen.
    static RectTransform Place(GameObject go, Transform parent, float x, float y, float w, float h)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        float ax = x + w / 2 < 640 ? 0f : x + w / 2 > 1280 ? 1f : 0.5f;
        rt.anchorMin = rt.anchorMax = new Vector2(ax, 1f);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x - 1920 * ax, -y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    static void Panel(Transform parent, string name, Sprite s, float x, float y, float w, float h, Color color)
    {
        var img = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image)).GetComponent<UnityEngine.UI.Image>();
        img.sprite = s; img.color = color;
        if (s.name == "Round")
        {
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = Mathf.Max(1f, 70f / h);
        }
        Place(img.gameObject, parent, x, y, w, h);
    }

    static void Label(Transform parent, string name, string text, Font font, int size, float x, float y, float w, float h, Color color)
    {
        var t = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Text)).GetComponent<UnityEngine.UI.Text>();
        t.text = text; t.fontSize = size; t.color = color;
        if (font != null) t.font = font;
        t.alignment = TextAnchor.MiddleLeft;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        Place(t.gameObject, parent, x, y, w, h);
    }

    static void Spray(Transform rider, Material mat)
    {
        var ps = new GameObject("Snow_Spray").AddComponent<ParticleSystem>();
        ps.transform.SetParent(rider, false);
        ps.transform.localPosition = new Vector3(-0.6f, -0.7f, 0);
        var main = ps.main;
        main.startLifetime = 0.6f; main.startSpeed = 0f; main.prewarm = true;
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.4f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var em = ps.emission; em.rateOverTime = 70f;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(0.3f, 0.1f, 0.1f);
        var vel = ps.velocityOverLifetime; vel.enabled = true;
        vel.x = new ParticleSystem.MinMaxCurve(-4f, -1.5f);
        vel.y = new ParticleSystem.MinMaxCurve(0.2f, 2f);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat; r.sortingOrder = 9;
    }

    static void Shape(Transform parent, string name, SpriteShape profile, Vector3[] p, float depth, bool shelf)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        var ctrl = go.AddComponent<SpriteShapeController>();
        ctrl.autoUpdateCollider = false;
        ctrl.spriteShape = profile;
        ctrl.splineDetail = 16;
        go.GetComponent<SpriteShapeRenderer>().sortingOrder = shelf ? 1 : 0;

        var sp = ctrl.spline;
        sp.Clear();
        sp.isOpenEnded = false;
        int n = p.Length;
        for (int i = 0; i < n; i++)
        {
            sp.InsertPointAt(i, new Vector3(p[i].x, p[i].y));
            sp.SetTangentMode(i, ShapeTangentMode.Broken);
            sp.SetHeight(i, 1f);
            float l = i > 0 ? (p[i].x - p[i - 1].x) / 3f : 0f;
            float r = i < n - 1 ? (p[i + 1].x - p[i].x) / 3f : 0f;
            sp.SetLeftTangent(i, new Vector3(-l, -l * p[i].z));
            sp.SetRightTangent(i, new Vector3(r, r * p[i].z));
        }
        // bottom corners (clockwise order keeps the snow lip on top)
        float low = p.Min(q => q.y) - depth;
        sp.InsertPointAt(n, new Vector3(p[n - 1].x, shelf ? p[n - 1].y - depth : low));
        sp.InsertPointAt(n + 1, new Vector3(p[0].x, shelf ? p[0].y - depth : low));
        sp.SetTangentMode(n, ShapeTangentMode.Linear);
        sp.SetTangentMode(n + 1, ShapeTangentMode.Linear);
        ctrl.RefreshSpriteShape();

        // Edge Collider 2D that follows exactly the top curve
        var pts = new System.Collections.Generic.List<Vector2>();
        bool cliffLeft = !shelf && p[0].x > 0;
        if (cliffLeft) pts.Add(new Vector2(p[0].x, p[0].y - 4f));
        for (int i = 0; i < n - 1; i++)
        {
            float h = (p[i + 1].x - p[i].x) / 3f;
            Vector2 a = new Vector2(p[i].x, p[i].y), d = new Vector2(p[i + 1].x, p[i + 1].y);
            Vector2 b = a + new Vector2(h, h * p[i].z), c = d - new Vector2(h, h * p[i + 1].z);
            for (int s = 0; s < 16; s++)
            {
                float t = s / 16f, u = 1 - t;
                pts.Add(u * u * u * a + 3 * u * u * t * b + 3 * u * t * t * c + t * t * t * d
                        + Vector2.up * SurfaceOffset);
            }
        }
        pts.Add(new Vector2(p[n - 1].x, p[n - 1].y + SurfaceOffset));
        if (!shelf && p[n - 1].x < 400) pts.Add(new Vector2(p[n - 1].x, p[n - 1].y - 4f));

        var edge = go.AddComponent<EdgeCollider2D>();
        edge.points = pts.ToArray();
        if (shelf)
        {
            edge.usedByEffector = true;
            go.AddComponent<PlatformEffector2D>().surfaceArc = 120f;
        }
        EditorUtility.SetDirty(ctrl);
    }

    static void Snow(Transform cam, Material mat)
    {
        var ps = new GameObject("Snowfall").AddComponent<ParticleSystem>();
        ps.transform.SetParent(cam, false);
        ps.transform.localPosition = new Vector3(3, 9, 8);
        var main = ps.main;
        main.startLifetime = 9f; main.startSpeed = 0f; main.maxParticles = 600; main.prewarm = true;
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.18f);
        var em = ps.emission; em.rateOverTime = 45f;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(40, 1, 1);
        var vel = ps.velocityOverLifetime; vel.enabled = true;
        vel.x = new ParticleSystem.MinMaxCurve(-1.5f, -0.3f);
        vel.y = new ParticleSystem.MinMaxCurve(-2.5f, -1.2f);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat; r.sortingOrder = 30;
    }

    // URP 2D projects need a Global Light 2D, otherwise sprites can look black.
    static void AddGlobalLight()
    {
        var type = TypeCache.GetTypesDerivedFrom<Behaviour>()
            .FirstOrDefault(t => t.FullName == "UnityEngine.Rendering.Universal.Light2D");
        if (type == null || UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null) return;
        var light = new GameObject("Global Light 2D").AddComponent(type);
        var prop = type.GetProperty("lightType");
        if (prop != null && prop.CanWrite) prop.SetValue(light, Enum.Parse(prop.PropertyType, "Global"));
    }

    static Transform Child(Transform parent, string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent);
        return t;
    }

    static SpriteRenderer Make(Transform parent, string name, Sprite s, float x, float y, float scale, int order)
    {
        var sr = new GameObject(name).AddComponent<SpriteRenderer>();
        sr.sprite = s; sr.sortingOrder = order;
        sr.transform.SetParent(parent, false);
        sr.transform.position = new Vector3(x, y, 0);
        sr.transform.localScale = Vector3.one * scale;
        return sr;
    }

    static GameObject Trigger(Transform parent, string name, Vector2 pos, Vector2 size)
    {
        var c = new GameObject(name).AddComponent<BoxCollider2D>();
        c.transform.SetParent(parent);
        c.transform.position = pos;
        c.size = size; c.isTrigger = true;
        return c.gameObject;
    }

    static string PathOf(string name, string ext) => AssetDatabase.FindAssets(name)
        .Select(AssetDatabase.GUIDToAssetPath)
        .FirstOrDefault(p => p.EndsWith("/" + name + ext));

    static T Find<T>(string name, string ext) where T : UnityEngine.Object
    {
        var p = PathOf(name, ext);
        return p == null ? null : AssetDatabase.LoadAssetAtPath<T>(p);
    }

    static Sprite[] Sprites(string name)
    {
        var p = PathOf(name, ".png");
        return p == null ? new Sprite[0] : AssetDatabase.LoadAllAssetsAtPath(p).OfType<Sprite>().ToArray();
    }
}
#endif