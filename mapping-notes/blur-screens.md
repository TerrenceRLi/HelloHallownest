# Blur screens to repaint (T-032 / T-033)

Each room has one blurred background screen ("BlurPlane"): a soft, out-of-focus picture of everything far behind the
room. The editor shows the snapshot taken from the ORIGINAL room, so reskinned rooms still look blue behind. Repaint it
in the target style - same pixel size, same composition (the same shapes in the same places, as blurred as the original),
Greenpath = deep green/teal haze with dark moss shapes; Fog Canyon = lavender/teal haze with soft bubbles.

Source: `<export>/<image>` (export = `%USERPROFILE%/AppData/LocalLow/Team Cherry/Hollow Knight/HelloHallownest_export`;
if `<export>/<room>/<image>` doesn't exist, it is `<export>/<image>`).
Save as `editor/assets/generated/Greenpath/blur/<room>.png` (T-032: the rooms marked GP first - they are reskinned to
Greenpath now) and `editor/assets/generated/FogCanyon/blur/<room>.png` (T-033). The editor picks them up by name.

| room | image | px | reskinned to Greenpath now |
|---|---|---|---|
| Cliffs_01 | `img/592a5c2964e7aa30587b.png` | 1800x2048 | GP |
| Cliffs_02 | `img/6ad4875364d32f56c7de.png` | 2048x803 | GP |
| Cliffs_03 | `img/9f3885ae4e0fb58e4edb.png` | 2048x793 | GP |
| Cliffs_04 | `img/ce919ae098e9b16adad8.png` | 2048x1537 | GP |
| Cliffs_05 | `img/28c0789ba134150b501a.png` | 2048x1060 | GP |
| Cliffs_06 | `img/8738b24d38e2a1a1b081.png` | 2048x603 | GP |
| Crossroads_01 | `img/1825312ef862604e7967.png` | 2048x505 | GP |
| Crossroads_02 | `img/7e8836676956dfcc4a21.png` | 2048x573 | GP |
| Crossroads_03 | `img/030b0bdd321edd2565ff.png` | 1096x2048 | GP |
| Crossroads_04 | `img/964d36f96fb73b5d866e.png` | 2048x442 | GP |
| Crossroads_05 | `img/ac070ac5a5d85f754465.png` | 2048x737 | GP |
| Crossroads_06 | `img/011dd433aa20e3a0b56a.png` | 1878x2048 | GP |
| Crossroads_07 | `img/6087903486f393446e84.png` | 646x2048 | GP |
| Crossroads_08 | `img/45e06186d3dd45aee604.png` | 2048x1669 | GP |
| Crossroads_09 | `img/e58427b0b2af236f0cd3.png` | 2048x570 | GP |
| Crossroads_10 | `img/a8428b1583ef5f04a5d9.png` | 2048x1011 | GP |
| Crossroads_11_alt | `img/baa0057633b42fcc0fc5.png` | 2048x451 | GP |
| Crossroads_12 | `img/f41c456bfd740d6dd537.png` | 2048x732 | GP |
| Crossroads_13 | `img/a0b5736793e45dc61d1d.png` | 2048x1671 | GP |
| Crossroads_14 | `img/b805637d0dcf4e9f2d49.png` | 1406x2048 | GP |
| Crossroads_15 | `img/0c573a52801b4e7e86e9.png` | 2048x688 | GP |
| Crossroads_16 | `img/cd58301ded564dd23444.png` | 2048x721 | GP |
| Crossroads_18 | `img/992d926999adc842a005.png` | 1933x2048 | GP |
| Crossroads_19 | `img/594f62712912d3728acd.png` | 2048x1908 | GP |
| Crossroads_21 | `img/068aeb5052aaa701563b.png` | 2048x484 | GP |
| Crossroads_22 | `img/b836e2a6b6a877b323d5.png` | 2048x842 | GP |
| Crossroads_25 | `img/2bad89ee2085276cd95f.png` | 2048x780 | GP |
| Crossroads_27 | `img/bf056cd2a77244f1cf2c.png` | 1157x2048 | GP |
| Crossroads_30 | `img/47132bce430ceab0e2ff.png` | 2048x1011 | GP |
| Crossroads_31 | `img/34c1742f85b0001d465e.png` | 2048x723 | GP |
| Crossroads_33 | `img/5833ccee4362264446e3.png` | 1987x2048 | GP |
| Crossroads_35 | `img/0e4eedb201dced99c3af.png` | 2048x516 | GP |
| Crossroads_36 | `img/971d25beb50a30874efb.png` | 2042x2048 | GP |
| Crossroads_37 | `img/91e8e0daa156d0a65b54.png` | 2048x961 | GP |
| Crossroads_38 | `img/35a96b6a14d66593203f.png` | 2048x484 | GP |
| Crossroads_39 | `img/e9b8c5a9a33503951ea5.png` | 2048x638 | GP |
| Crossroads_40 | `img/fe23ae60fa762d88c783.png` | 2048x491 | GP |
| Crossroads_42 | `img/521802e29f2bddb5f801.png` | 2048x516 | GP |
| Crossroads_43 | `img/47657e8b61244a8b3749.png` | 2048x588 | GP |
| Crossroads_45 | `img/1cf80c0d5aebf394ee6d.png` | 2048x1504 | GP |
| Crossroads_46 | `img/f9fe468a8967c0c03480.png` | 2048x841 | GP |
| Crossroads_47 | `img/fd2261f62075b1ae5590.png` | 2048x755 | GP |
| Crossroads_48 | `img/3f49ccf638c68ffc07f5.png` | 2048x598 | GP |
| Crossroads_49 | `img/6a208edaa5fceeb152ca.png` | 1783x2048 | GP |
| Crossroads_50 | `img/65eaa8ae32bc3e85f99e.png` | 2048x351 | GP |
| Fungus1_28 | `img/1141b2dd4359274d2e47.png` | 2048x1045 | GP |
| Fungus3_03 | `img/25be72aa3b33ab577921.png` | 2048x530 | GP |
| Grimm_Main_Tent | `img/522457fcd09d909bec8e.png` | 2048x1489 | GP |
| Room_Jinn | `img/b8bbd60579315d9dba97.png` | 2048x1366 | GP |
| Room_Ouiji | `img/c92f5d6e7a61e9fb33be.png` | 2048x1366 | GP |
| Room_Sly_Storeroom | `img/fbe457a16007e416aacb.png` | 2048x960 | GP |
| Room_Town_Stag_Station | `img/15bb352b3d71b1ef326f.png` | 2048x605 | GP |
| Room_temple | `img/665ea23af71e23f6a6a7.png` | 2048x947 | GP |
| Town | `img/e161e7ae512140b3470c.png` | 2048x573 | GP |
| Fungus1_01 | `img/ea0ae769d387719b741f.png` | 2048x386 |  |
| Fungus1_01b | `img/1917946bc953182799ef.png` | 1707x2048 |  |
| Fungus1_02 | `img/351cbfbc4fc4755c7c6c.png` | 1496x2048 |  |
| Fungus1_03 | `img/9d2f8b2e18e3db96076c.png` | 2048x1275 |  |
| Fungus1_04 | `img/37db97f618d833dac14f.png` | 2048x1138 |  |
| Fungus1_05 | `img/505223365c5f69b1f62b.png` | 918x2048 |  |
| Fungus1_06 | `img/6a8df493f49e46e83d55.png` | 2048x454 |  |
| Fungus1_07 | `img/d865bcafbed393ecdbd3.png` | 2048x1938 |  |
| Fungus1_08 | `img/0fd6546726adb647c829.png` | 2048x1607 |  |
| Fungus1_10 | `img/8e32913bb0dcf9816dc1.png` | 2048x337 |  |
| Fungus1_11 | `img/1f781171b6c4325e77f1.png` | 1287x2048 |  |
| Fungus1_12 | `img/2e3b2e0e14f3c63f86ea.png` | 1210x2048 |  |
| Fungus1_13 | `img/189da7b775e653163d59.png` | 2048x420 |  |
| Fungus1_14 | `img/2db2d415701c542415ec.png` | 2048x499 |  |
| Fungus1_15 | `img/51742c9bab77762bc37d.png` | 2048x1537 |  |
| Fungus1_16_alt | `img/2357e13c0ea7ecf40c68.png` | 2048x1118 |  |
| Fungus1_17 | `img/58e000b5a6c56e189076.png` | 2048x690 |  |
| Fungus1_19 | `img/f3e6b18d013356bc09ce.png` | 2048x609 |  |
| Fungus1_20_v02 | `img/100a9a3f2d8bb41cee21.png` | 2048x333 |  |
| Fungus1_21 | `img/d9825320a5a0fb831f98.png` | 2048x1201 |  |
| Fungus1_22 | `img/babd86ea80c18d8c3383.png` | 737x2048 |  |
| Fungus1_25 | `img/5074d5b139b6bb2d0ec1.png` | 2048x562 |  |
| Fungus1_26 | `img/b6aec9f9a19c18e3c08e.png` | 2048x1103 |  |
| Fungus1_29 | `img/6c6f9c6c3861b79c4f62.png` | 2048x899 |  |
| Fungus1_30 | `img/3028ae08f4b44477e0a9.png` | 2048x514 |  |
| Fungus1_31 | `img/902e216bc0f431b963dc.png` | 610x2048 |  |
| Fungus1_32 | `img/eafb0f89fcd02a886d7e.png` | 2048x981 |  |
| Fungus1_34 | `img/2696286cb0c397fb3bae.png` | 2048x530 |  |
| Fungus1_35 | `img/2d9d629e522ec897c238.png` | 2048x719 |  |
| Fungus1_36 | `img/59e8a4e6d76d86df465b.png` | 2048x1652 |  |
| Fungus1_37 | `img/7a97abd8264a5a613c4c.png` | 2048x1291 |  |
| Fungus1_Slug | `img/301f0f852b69a0e76fa6.png` | 1470x2048 |  |
| Fungus3_01 | `img/1af5149de1c1d2303d0e.png` | 1057x2048 |  |
| Fungus3_02 | `img/5549b91c7ecf687f22ac.png` | 749x2048 |  |
| Fungus3_24 | `img/8da2ffae1f0470a4fa96.png` | 2048x567 |  |
| Fungus3_25 | `img/8597b1fbf8a44a2261ea.png` | 2048x868 |  |
| Fungus3_25b | `img/6dc6ecaad965e7da64c6.png` | 2048x583 |  |
| Fungus3_26 | `img/c83ec78799514a12c0cd.png` | 693x2048 |  |
| Fungus3_27 | `img/1c164483691833a3b98b.png` | 2048x794 |  |
| Fungus3_28 | `img/a0a61bb3e6b1075f92a8.png` | 2048x1300 |  |
| Fungus3_30 | `img/93fe8247253d27db45a8.png` | 2048x1149 |  |
| Fungus3_34 | `img/c5fe9c72e83aeb9b9aae.png` | 2048x369 |  |
| Fungus3_35 | `img/fc617a0d3472c5d535fc.png` | 2048x783 |  |
| Fungus3_44 | `img/e921edd2fbabc56f07da.png` | 2048x1283 |  |
| Fungus3_47 | `img/db999ce9b7425d191daa.png` | 2048x1004 |  |
| Fungus3_archive | `img/4a5806546794d5149f54.png` | 2048x607 |  |
| Room_nailmaster_02 | `img/7f20f577f926fcbe980d.png` | 2048x961 |  |
| Tutorial_01 | `img/02a636bf57e3d60e9686.png` | 2048x820 |  |
