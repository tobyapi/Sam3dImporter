# SAM3D Object Importer for Unity

Unity で SAM3D Objects の `.ply` ファイルをレンダリングするための軽量なインポーター兼レンダラーです。

[sofa.png](https://github.com/tobyapi/Sam3dImporter/blob/docs/sofa.png)

## Requirements

* Unity 2021.3 LTS 以降 (ComputeBuffer が動作する環境)

## Installation

このリポジトリを Clone して、 Package Manager で読み込んでください。

## Usages

1.  **マテリアルの作成**:
    * Project ウィンドウで右クリック > `Create` > `Material`
    * 作成したマテリアルの Shader を `Custom/Sam3dUnlit` に変更します

2.  **GameObject のセットアップ**:
    * シーンに空の GameObject を作成します
    * `UnlitSam3dObjectRenderer` コンポーネントをアタッチします

3.  **ファイルの読み込み**:
    * インスペクタの `Splat Material` 欄に、1で作成したマテリアルをセットします
    * `Ply File` 欄に、表示したい `.ply` ファイル（Assetsフォルダ内にあるもの）をドラッグ＆ドロップします
    * 自動的に描画が開始されます

### 設定項目 (Inspector)

#### File Settings
* **Ply File**: 読み込む `.ply` アセット
* **Ply File Path**: ファイルのパス（自動入力されます）

#### Import Settings (Reload required)
* **Use Sam 3D Coords**: SAM3D の座標系（Up=+Z, Back=+Y）を Unity 座標系に変換するかどうか
* **Invert X/Y/Z**: 座標軸の反転設定。読み込み時に頂点データを反転させます

#### Rendering Settings
* **Point Size**: 点の大きさの倍率。データが小さすぎて見えない場合はここを大きくしてください
* **Color Tint**: 点群全体に乗算する色
    * シェーダー側の `Override Data Color` を ON にすると、元の色を無視してこの色で塗りつぶします

## 技術的詳細

このレンダラーは EWA Splatting（共分散行列による楕円描画）ではなく、**View-Space Billboard（常にカメラを向く正円）** を採用しています。
