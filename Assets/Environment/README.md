# 360 實景遠景（預留）

把夜市的 360 全景照片（2:1，例如 8192×4096）放在這個資料夾，做成材質：
1. 照片 Inspector：Texture Shape = 2D，Wrap Mode = Clamp
2. Create → Material，Shader 選 `Skybox/Panoramic`，Spherical (Texture) 指定照片
3. 材質存成 `Assets/Environment/Sky360.mat`
4. 選單 Night Market → Rebuild Market Scene

有 `Sky360.mat` 時，場景會用實景當天空與遠景，不再產生方塊大樓；刪掉就恢復原樣。
