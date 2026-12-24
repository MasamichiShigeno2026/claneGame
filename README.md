# 3Dクレーンゲーム

Unity で制作した、3D のクレーンゲームです。ゲームセンターのクレーンゲームのように、**ボタンを押している間だけクレーンが動き、離した瞬間に位置が確定**します。景品は物理演算で積み重なり、アームのパワーと景品の重さによって、**運んでいる途中に滑り落ちる**ことがあります。見た目は、レトロなゲームセンター（ネオン）の雰囲気です。スマホの縦画面を基準に作り、Android・iPhone・WEB・Windows で遊べることを目指しています。

| 項目 | 内容 |
|---|---|
| 開発環境 | Unity 6.3 LTS（6000.3.25f1）/ C# |
| 対象 | Android / iPhone / WEB（WebGL）/ Windows |
| 画面 | 縦向き（基準：iPhone 16 Plus、基準解像度 1080 × 2340） |
| 入力 | キーボード、タッチ・マウス（画面のボタン） |
| ビルド・実機での動作確認 | Windows：ビルドして動作確認済み。iPhone / Android / WEB：未確認 |
| 文書バージョン | v1.0.1（2026-12-23） |

<!-- スクリーンショットや動画を追加する場合は、ここに貼ってください -->

---

## 目次

1. [遊び方](#1-遊び方)
2. [特徴](#2-特徴)
3. [システム仕様](#3-システム仕様)
4. [画面と対応環境](#4-画面と対応環境)
5. [オブジェクト構成](#5-オブジェクト構成)
6. [スクリプト仕様](#6-スクリプト仕様)
7. [セットアップ](#7-セットアップ)
8. [調整のしかた](#8-調整のしかた)
9. [開発状況とロードマップ](#9-開発状況とロードマップ)
10. [既知の注意点](#10-既知の注意点)
11. [素材・クレジット](#11-素材クレジット)
12. [更新履歴](#12-更新履歴)

---

## 1. 遊び方

### 1.1 目的

クレーンを操作して景品をつかみ、出口（取り出し口）まで運んで獲得します。決められた回数のプレイが終わると、獲得数、スコア、獲得した景品の画像が表示されます。

### 1.2 画面の流れ

```mermaid
flowchart LR
    Title["TitleScene<br/>スタート画面"] -- "スタート" --> Game["GameScene<br/>ゲーム"]
    Title -- "あそびかた" --> HowTo["説明の画面"]
    HowTo -- "閉じる" --> Title
    Game -- "回数が尽きる" --> Result["結果の画面"]
    Result -- "もう一度" --> Game
    Result -- "タイトルへ" --> Title
```

スタート画面の「終了」ボタンは、**Windows でのみ表示**されます（スマホと WEB では、自動で隠れます）。

### 1.3 操作

| 操作 | キーボード | 画面のボタン（タッチ・マウス） |
|---|---|---|
| 横に動かす | `A` / `D`、`←` / `→`（押している間） | **右ボタン**（押している間） |
| 横の位置を決める | キーを**離す** | ボタンを**離す** |
| 奥に動かす | `W` / `S`、`↑` / `↓`（押している間） | **上ボタン**（押している間） |
| 奥行きの位置を決める | キーを**離す** | ボタンを**離す** |

- 横の位置を決める間は、横の操作だけが効きます。奥行きを決める間は、奥行きの操作だけが効きます。
- 一度も押していない状態では、位置は確定しません。押して、離して、確定します。
- 降下が始まったあとは、操作できません。
- **画面のボタンは、右と上の2つだけ**です（本物のクレーンゲームと同じ）。今押せるボタンはピンク、押せないボタンは**灰色**で表示され、押している間は濃い色に変わります。
- 画面のボタンは、**すべての環境で表示**されます。パソコンや WEB では、マウスでも押せます。キーボードでも、操作できます。

### 1.4 1プレイの流れ

1. 横方向の操作で、クレーンを動かし、離して確定する。
2. 奥行き方向の操作で、クレーンを動かし、離して確定する。
3. クレーンが**下がりながら、アームが開く**。
4. 一番下で、**アームが閉じて、景品をつかむ**。
5. クレーンが上がる。**つかみが弱いと、途中で景品が落ちる**。
6. クレーンが、初期位置（取り出し口の真上）に戻る。
7. アームが開いて景品を離し、**景品が取り出し口に落ちて獲得**になる。獲得した景品は、取り出し口に残る。
8. 獲得したときは、ネオン管とライトが、点滅する。
9. アームが閉じて、次のプレイへ。

### 1.5 ルール

| 項目 | 内容 |
|---|---|
| プレイ回数 | 初期値は 5 回。**降下が始まった時点で、1回消費**する |
| スコア | 獲得した景品の**ポイントの合計** |
| 獲得数 | 獲得した景品の**個数** |
| 終了 | 回数が尽きて、最後のプレイが終わると、結果の画面を表示する |
| 結果の画面 | 獲得数、スコア、**獲得した景品の画像**を表示する。「もう一度」でやり直し、「タイトルへ」でスタート画面に戻る |

---

## 2. 特徴

| 特徴 | 内容 |
|---|---|
| 離して確定する操作 | 本物のクレーンゲームのように、ボタンを離した位置で決まる |
| 2段階の位置決め | 横方向 → 奥行き方向の順に決める |
| アームの演出 | 降下しながら開いて景品を囲み、下で閉じてつかむ |
| 物理演算の景品 | Rigidbody による重なり、押し出し、落下。獲得した景品は、取り出し口に残る |
| アームのパワー | **アームのパワー ÷ 景品の質量**で、つかみの強さが決まる |
| 景品の種類 | お菓子の箱・缶。重さとポイントが違う（重いほど難しく、高得点） |
| レトロなネオンの見た目 | ネオンの床・壁・看板、光るネオン管 |
| ゲット演出 | 獲得したときに、ネオン管とライトが点滅する |
| マルチプラットフォーム | 縦画面を基準に、キーボードとタッチ・マウスの両方に対応。横長の画面では、左右に黒帯を出す |
| UI | スタート画面、スコア、残りプレイ回数、結果の画面（獲得した景品の画像つき） |
| 音 | BGM と、動作ごとの効果音 |

---

## 3. システム仕様

### 3.1 全体の構成

スクリプト同士は、**イベント**で連携しています。クレーンの動作を担当するスクリプトは、UI や音のことを知らず、出来事を通知するだけです。

```mermaid
flowchart LR
    Buttons["HoldButton<br/>画面のボタン"]
    Crane["CraneController<br/>クレーンの動作"]
    Goal["PrizeGoal<br/>出口の判定"]
    Manager["CraneGameManager<br/>スコア・回数・UI"]
    Touch["TouchControls<br/>ボタンの押せる/押せない"]
    Audio["CraneAudio<br/>BGM・効果音"]
    Effect["GetEffect<br/>ゲット演出"]

    Buttons -- "VirtualInput" --> Crane
    Crane -- "PlayStarted / PlayEnded / PrizeReleased" --> Manager
    Goal -- "PrizeObtained / PrizeCollected" --> Manager
    Goal -- "PrizeObtained" --> Audio
    Goal -- "PrizeObtained" --> Effect
    Crane -- "StateChanged" --> Touch
    Manager -- "GameEnding" --> Touch
    Crane -- "StateChanged / PrizeGrabbed / PrizeMissed / PrizeSlipped" --> Audio
    Manager -- "GameEnded" --> Audio
```

### 3.2 クレーンの状態遷移

クレーンの動作は、次の 8 つの状態で管理しています。

```mermaid
stateDiagram-v2
    [*] --> MoveX
    MoveX --> MoveZ : 横の操作を離す
    MoveZ --> Down : 奥行きの操作を離す（1プレイ消費）
    Down --> Grab : 降下とアームの開きが完了
    Grab --> Up : アームが閉じ、待機後につかむ判定
    Up --> Return : 最上点に到達
    Return --> Release : 初期位置に到着
    Release --> Close : 景品を離し、落ちるのを待つ
    Close --> MoveX : アームが閉じ終わる（1プレイ終了）
```

| 状態 | クレーン本体 | アーム | 景品 | 画面のボタン |
|---|---|---|---|---|
| `MoveX` | 横に移動（押している間） | 閉じている | － | 右：押せる／上：灰色 |
| `MoveZ` | 奥行きに移動（押している間） | 閉じている | － | 右：灰色／上：押せる |
| `Down` | 頭とアームが一緒に下がる | **降下しながら開く** | － | どちらも灰色 |
| `Grab` | 停止 | 閉じる。閉じ終わって待機後に判定 | **つかむ判定** | どちらも灰色 |
| `Up` | 頭とアームが一緒に上がる | 閉じたまま | 運搬中（握力が足りなければ途中で落ちる） | どちらも灰色 |
| `Return` | 初期位置（X/Z）へ戻る | 閉じたまま | 運搬中 | どちらも灰色 |
| `Release` | 停止 | 開く（少し開いたら景品を離す）。待機 | **離して落とす** | どちらも灰色 |
| `Close` | 停止 | 閉じる | － | どちらも灰色 |

### 3.3 移動範囲

- 移動の基準は、**Play 開始時の位置（初期位置）**です。
- 座標は、**親から見たローカル座標**で扱います。
- 初期位置から `+X` 方向に `Range X`、`+Z` 方向に `Range Z` の範囲だけ動きます。
- 高さ（Y）は、降下と上昇のときだけ、`Lift` が動かします。

| 軸 | 範囲 |
|---|---|
| X | 初期位置 〜 初期位置 + `Range X` |
| Z | 初期位置 〜 初期位置 + `Range Z` |

### 3.4 入力

- 入力は、**キーボード**（`Input.GetAxisRaw`）と、**画面のボタン**（`VirtualInput`）の両方を読み、キーボードが 0 のときだけ、画面のボタンの値を使います。
- 画面のボタンは、`HoldButton` が、押している間だけ `VirtualInput` に値を加え、離すと取り消します。
- 押している途中でボタンが押せない状態になったり、非表示になったりした場合は、離したものとして扱います。
- 画面のボタンは、初期設定では、すべての環境で表示されます（`TouchControls` の `Hide On Desktop` をオンにすると、タッチ非対応の環境では隠せます）。

### 3.5 アームの開閉

- **閉じた状態**：Scene で置いた、`LeftPivot` / `RightPivot` の Position と Rotation。降下を始める直前の姿勢を記録して、基準にします。
- **開いた状態**：Inspector で指定した、Pivot の Position と Rotation。
- 開閉は、閉じた状態と開いた状態の間を、`Arm Time`（秒）かけて補間します（位置は Lerp、回転は Slerp）。
- 降下中は、降下と開閉を**同時に**行い、両方が終わったら、つかむ動作へ進みます。

### 3.6 つかむ判定とアームのパワー

アームが閉じ終わったとき、`GrabPoint` を中心とした球（半径 `Grab Radius`）の中で、`Prize` タグが付いた Rigidbody のうち、**最も近い 1 つ**をつかみます。範囲内に景品がなければ、何もつかめません。**取り出し口に入った景品（獲得済み）は、つかめません**。

```mermaid
flowchart TD
    A["Grab: アームが閉じ終わり、待機が終わる"] --> B{"GrabPoint の範囲内に<br/>景品がある?<br/>（獲得済みは除く）"}
    B -- "ない" --> C["何もつかまずに Up へ"]
    B -- "ある" --> D["最も近い景品をアームに固定する"]
    D --> E["握力比を計算する"]
    E --> F{"握力比 1 以上?"}
    F -- "はい" --> G["出口の上まで運ぶ"]
    F -- "いいえ" --> H["上昇の途中で景品を落とす"]
```

**握力比**

```text
握力比 = アームのパワー ÷ 景品の質量
         × （1 − 中心からのずれ × Off Center Penalty）
         × （1 ± Grip Randomness）
```

| 要素 | 内容 |
|---|---|
| アームのパワー | `Arm Power`（初期値 5） |
| 景品の質量 | 景品の Rigidbody の `Mass` |
| 中心からのずれ | `GrabPoint` から景品までの距離 ÷ `Grab Radius`（0 = 中心、1 = 範囲の端） |
| ばらつき | 毎回、握力比に ±`Grip Randomness`（初期値 15%）のランダムな揺れを加える |

**結果**

- 握力比が **1 以上**：最後まで運べる
- 握力比が **1 未満**：上昇の進み具合が**握力比と同じ割合**になった時点で、景品を落とす（握力比 0.5 なら、上昇の半分の高さで落ちる）

つかんだ景品は、物理演算を止めて（`Is Kinematic`）、`GrabPoint` の子にして、アームと一緒に動かします。離すときは、親子関係を解除して、物理演算を戻します。

### 3.7 出口（取り出し口）と獲得

- 出口は、初期位置の真下に置いた、`Is Trigger` の Collider です。周りを低い壁で囲んで、**景品が転がり出ない取り出し口**にします。
- 景品が出口に入ると、その景品の**ポイントを加算**します。**景品は削除せず、取り出し口に残ります**（やり直すときは、シーンの読み込みで消えます）。
- 判定は、出口に入った瞬間（`OnTriggerEnter`）と、入っている間（`OnTriggerStay`）の両方で行います。景品が積み重なっていても、離した瞬間に出口の中にいた景品でも、数えられます。
- **アームがつかんでいる間（`Is Kinematic`）は、数えません**。離して、物理演算に戻った時点で数えます。
- 数えた景品には、`Collected` の印を付けます。二重に数えることはなく、出口の外へ転がっても、数えたままです。
- `Prize` スクリプトが付いていない景品は、1 点です。
- 数えなかった物と、その理由を、Console に表示できます（`PrizeGoal` の `Log Rejected`）。

### 3.8 ゲームの進行と終了

1. 降下が始まると、残り回数が 1 減ります。
2. 1プレイが終わったとき、残り回数が 0 なら、**ゲームの終了処理**に入ります。

```mermaid
flowchart TD
    A["最後のプレイが終わる"] --> B["GameEnding を通知<br/>画面のボタンを灰色のまま固定、クレーンを停止"]
    B --> C["最後に離した景品が、出口に入る（数え済み）<br/>または落ちて止まるまで待つ（上限 10 秒）"]
    C --> D["Result Delay だけ待つ"]
    D --> E["結果の画面を表示<br/>獲得数・スコア・獲得した景品の画像（GameEnded）"]
```

- 出口に入った景品は、その時点でスコアに加算されるので、結果の画面には、必ず反映されます。
- 出口の外で止まった景品は、スコアに数えられません。
- 運搬の途中で落とした景品、何もつかめなかった場合は、待たずに結果が出ます。
- 結果の画面には、獲得した景品の画像（`Prize` の `Icon`）を、獲得した順に並べます。1つも獲得していないときは、並べる場所ごと隠します。

### 3.9 音

| 項目 | 鳴るタイミング |
|---|---|
| BGM | ゲーム開始から、ゲーム終了までループ |
| 移動音 | クレーンが動いている間（X/Z の移動、降下、上昇、帰還） |
| アームが開く | 降下が始まったとき、景品を離すとき |
| アームが閉じる | つかむとき、離したあとに元に戻るとき |
| つかんだ | 範囲内の景品を、つかめたとき |
| つかめなかった | 範囲内に景品がなく、何もつかめなかったとき |
| 落ちた | 運んでいる途中で、景品が落ちたとき |
| 獲得（`PrizeGet`） | 景品が出口に入ったとき |
| ゲーム終了 | 結果の画面が出たとき（BGM は止まる） |

### 3.10 ゲット演出

景品を獲得するたびに、ネオン管の光と、ライトの明るさを、**3回、点滅**させます（`GetEffect`）。

| 対象 | 元の値 | 光らせたときの値 |
|---|---|---|
| ネオン管（Material `CabinetNeon` の Emission の Intensity） | 3.5 | 8 |
| `CabinetLight`（Light の Intensity） | 200 | 2000 |

- HDR カラーの Intensity は、明るさの段数（1 増えるごとに 2 倍）なので、3.5 から 8 へは、約 22 倍の明るさです。ライトは、倍率（10 倍）で計算します。
- ネオン管の Material は、実行中だけコピー（インスタンス）を使うので、元の Material は、書き換わりません。
- 点滅の途中で、次の景品を獲得したら、最初からやり直します。最後は、必ず元の明るさに戻ります。

---

## 4. 画面と対応環境

### 4.1 基準サイズ

| 項目 | 設定 |
|---|---|
| 向き | 縦（Portrait）に固定 |
| 基準の端末 | iPhone 16 Plus（2796 × 1290 ピクセル、縦横比 約 19.5 : 9） |
| 基準の解像度 | **1080 × 2340**（同じ縦横比で、扱いやすい数字） |
| Canvas Scaler | `Scale With Screen Size`、`Reference Resolution` 1080 × 2340。`Match` は、`ScreenFrame` が、画面の形に合わせて、自動で切り替える |

### 4.2 環境ごとの設定

| 環境 | 設定の目安 |
|---|---|
| iPhone / Android | 向きは縦に固定。画面いっぱいに表示する |
| Windows | `Fullscreen Mode` を Windowed、`Default Is Native Resolution` をオフ、`Default Screen Width` / `Height` を 540 × 1170、`Resizable Window` をオン |
| WEB（WebGL） | `Default Canvas Width` / `Height` を 540 × 1170 |

### 4.3 画面の大きさ・形への対応

| 対応 | 内容 |
|---|---|
| 縦長の枠（`ScreenFrame`） | 画面が 9 : 16 より横長のとき（パソコンや WEB の横長ウィンドウなど）は、**左右に黒帯**を出して、縦長の枠に収める。3D のカメラ、UI の枠（`GameFrame`）、Canvas の拡大縮小を、同じ枠に合わせる |
| セーフエリア（`SafeArea`） | 切り欠き（Dynamic Island など）やホームバーに隠れないよう、UI を安全な範囲に収める |
| カメラの画角（`CameraFit`） | 縦横比が違う端末でも、基準の画面で見えていた**横幅が切れない**よう、画角を自動で調整する |
| フレームレート（`GameBootstrap`） | 起動時に 60fps を指定する（モバイルの初期値が 30fps になることがあるため） |
| 終了ボタン | スマホと WEB では、自動で隠す |

### 4.4 ScreenFrame の仕組み

- 画面の縦横比が、`Max Aspect`（初期値 9 : 16）より横長なら、その比率の枠を、画面の中央に作ります。それより縦長（スマホなど）なら、画面全体が枠になります。
- 枠の外（黒帯）は、背景用のカメラ（実行時に自動で作る）が、`Bar Color` で塗りつぶします。
- `Canvas Scaler` の `Match` は、基準の範囲（1080 × 2340）が、画面にすべて収まるように、幅か高さのどちらかに、自動で合わせます。
- 画面全体を覆う、暗い背景のパネル（結果の画面など）は、黒帯の部分まで覆います。

### 4.5 Game ビューでの確認用の解像度

| 名前 | 幅 × 高さ | 用途 |
|---|---|---|
| iPhone 16 Plus | 1290 × 2796 | 基準の端末 |
| Android（一般的な縦長） | 1080 × 2400 | 少し短い縦長の端末 |
| Windows / WEB（縦長） | 540 × 1170 | 縦長のウィンドウ |
| 横長（黒帯の確認） | 1920 × 1080 | 左右に黒帯が出ることを確認する |

---

## 5. オブジェクト構成

### 5.1 クレーン

```text
Crane                    X/Z の移動を担当（CraneController を付ける）
└ Lift                   上下の移動を担当（Rigidbody: Is Kinematic、Use Gravity オフ）
   ├ CraneBody           クレーンの頭
   ├ GrabPoint           つかむ範囲の中心（空のオブジェクト）
   ├ LeftPivot           左アームの支点（開閉の基準）
   │  ├ ArmLeft          左アームの上側
   │  └ LeftTipPivot     左アームの折れ曲がる点
   │     └ LeftTip       左アームの先端
   └ RightPivot          右アームの支点
      ├ ArmRight
      └ RightTipPivot
         └ RightTip
```

- アームは左右 2 本で、それぞれ上側と先端の 2 つの部品からなる、かぎ爪の形です。
- 頭（`CraneBody`）とアームは、`Lift` にまとめて、降下のときに一緒に動かします。
- `Crane` と `Lift` の Scale は、`(1, 1, 1)` にします。
- `GrabPoint` は、2 本のアームの先端の間（先端のほんの少し上）に置きます。

### 5.2 ゲームシーン（GameScene）

| オブジェクト | 内容 |
|---|---|
| 筐体 | 床、壁、天井（ネオンの床・壁の画像を使用） |
| ネオン管 | 筐体の縁に置いた細い Cube。Material `CabinetNeon`（Emission） |
| 看板・ガラス | 看板（`Sign_CraneGame`）と、ガラスの反射（`Glass_Streaks`）の Quad。どちらも Collider なし |
| `CabinetLight` | 筐体の中を照らす Point Light |
| `Prize`（景品） | 3 種類の Prefab（ミニ箱、缶、ギフト箱）。Rigidbody、Collider、`Prize` タグ、`Prize` スクリプト |
| `Goal`（出口） | 初期位置の真下。`Is Trigger` の Box Collider（高め）と `PrizeGoal`。周りを低い壁で囲み、取り出し口にする |
| `Main Camera` | `CameraFit` |
| `ScreenFrame` | `ScreenFrame` |
| `GameManager` | `CraneGameManager` |
| `AudioManager` | `CraneAudio` |
| `GetEffect` | `GetEffect` |
| `Canvas` | 下の UI の階層を参照 |

```text
Canvas                       Canvas Scaler：1080 × 2340
├ GameFrame                  縦長の枠（ScreenFrame が、大きさを決める）
│  └ SafeAreaRoot            SafeArea を付ける
│     ├ ScoreText            スコア
│     ├ PlaysText            残り回数
│     └ TouchControls        TouchControls を付ける
│        ├ Hint              説明の文字
│        ├ RightButton       Image + HoldButton（Horizontal / 1）
│        └ UpButton          Image + HoldButton（Vertical / 1）
└ ResultPanel                結果の画面（画面全体を覆う）
   ├ ResultText              獲得数とスコア
   ├ PrizeList               獲得した景品の画像を並べる（Horizontal Layout Group）
   ├ RetryButton             「もう一度」
   └ TitleButton             「タイトルへ」
```

- 背景を暗くして、後ろの操作を止めるパネル（`ResultPanel`）は、`GameFrame` の**外**に置きます。

### 5.3 スタート画面（TitleScene）

```text
Canvas
├ Background                 背景の画像（Canvas 直下の、いちばん後ろ。Aspect Ratio Fitter：Envelope Parent）
├ GameFrame                  縦長の枠（ScreenFrame が、大きさを決める）
│  ├ TitleText               タイトル
│  ├ StartButton             「スタート」
│  ├ HowToButton             「あそびかた」
│  └ QuitButton              「終了」（スマホと WEB では、自動で隠れる）
└ HowToPanel                 背景（画面全体を覆い、後ろのボタンを押せなくする）
   └ Window                  Vertical Layout Group + Content Size Fitter（中身の大きさに合わせて変わる）
      ├ HowToText            操作の説明
      └ CloseButton          「閉じる」
ScreenFrame                  ScreenFrame を付ける空のオブジェクト
TitleManager                 TitleMenu を付ける空のオブジェクト
```

---

## 6. スクリプト仕様

配置場所：`Assets/Scripts/`

| ファイル | 付けるオブジェクト | 役割 |
|---|---|---|
| `CraneController.cs` | `Crane` | クレーンの移動、上下、アームの開閉、つかむ処理 |
| `Prize.cs` | 景品の Prefab | 景品の名前、ポイント、結果の画面に並べる画像 |
| `PrizeGoal.cs` | `Goal` | 出口に入った景品の獲得判定（景品は削除しない） |
| `CraneGameManager.cs` | `GameManager` | スコア、残り回数、UI の表示、獲得した景品の一覧、ゲームの終了とやり直し |
| `CraneAudio.cs` | `AudioManager` | BGM と効果音の再生 |
| `GetEffect.cs` | `GetEffect` | 獲得したときの、ネオン管とライトの点滅 |
| `TitleMenu.cs` | `TitleManager` | スタート画面のボタンの処理 |
| `HoldButton.cs` | 画面のボタン（Image） | 押している間だけ入力を出す。押している／押せない状態で画像を切り替える。`VirtualInput`（仮想の入力）も、このファイルにある |
| `TouchControls.cs` | `TouchControls` | クレーンの状態に合わせて、ボタンを押せる／押せない（灰色）にする |
| `ScreenFrame.cs` | `ScreenFrame` | 縦長の枠に収めて表示する（横長の画面では、左右に黒帯） |
| `SafeArea.cs` | `SafeAreaRoot` | UI を、画面の安全な範囲に収める |
| `CameraFit.cs` | `Main Camera` | 縦横比に合わせて、カメラの画角を調整する |
| `GameBootstrap.cs` | （配置不要） | 起動時の共通設定（60fps） |

> **注意**：スクリプト同士が、イベントでつながっています。上の 13 本は、**同じバージョンで揃えて**ください。一部だけ古いと、コンパイルエラーになります。

### 6.1 CraneController

<details>
<summary>パラメータ一覧</summary>

**移動**

| 項目 | 初期値 | 説明 |
|---|---|---|
| Speed | 2 | 横・奥行きの移動速度 |
| Range X | 6 | 初期位置から +X 方向への移動可能距離 |
| Range Z | 6 | 初期位置から +Z 方向への移動可能距離 |
| Return Speed | 2 | 初期位置へ戻る速度 |

**上下**

| 項目 | 初期値 | 説明 |
|---|---|---|
| Lift | － | 上下に動かすオブジェクト（`Lift`） |
| Down Distance | 3 | 降下する距離 |
| Down Speed | 1.5 | 降下速度 |
| Up Speed | 1.5 | 上昇速度 |

**アームの開閉**

| 項目 | 初期値 | 説明 |
|---|---|---|
| Left Pivot / Right Pivot | － | 左右アームの支点 |
| Left Open Position / Rotation | （要設定） | 開いた時の `LeftPivot` の Position / Rotation。現在の設定：Position (-5.37, 2.95, 0)、Rotation (0, 0, -65) |
| Right Open Position / Rotation | （要設定） | 開いた時の `RightPivot` の Position / Rotation。現在の設定：Position (1.63, 4.75, 0)、Rotation (0, 0, 65) |
| Arm Time | 0.6 | 開閉にかかる時間（秒） |
| Grab Wait | 0.3 | 閉じてから、つかむ判定までの間（秒） |
| Release Wait | 0.5 | 離してから、アームを閉じるまでの間（秒） |

**景品をつかむ**

| 項目 | 初期値 | 説明 |
|---|---|---|
| Grab Point | － | 2 本のアームの間に置いた、空のオブジェクト |
| Grab Radius | 0.5 | つかめる範囲（半径）。選択中は、Scene ビューに黄色い球で表示 |
| Prize Tag | `Prize` | 景品のタグ名 |

**アームのパワー**

| 項目 | 初期値 | 説明 |
|---|---|---|
| Arm Power | 5 | アームのパワー |
| Off Center Penalty | 0.5 | 中心から外れたとき、握力が下がる割合（0 = 影響なし） |
| Grip Randomness | 0.15 | 握力のばらつき（0.15 = ±15%） |
| Log Grip Info | オン | 握力比を Console に表示する |

</details>

<details>
<summary>公開イベント・メソッド</summary>

| 名前 | 種類 | 内容 |
|---|---|---|
| `PlayStarted` | イベント | 降下が始まったとき（1プレイの消費） |
| `PlayEnded` | イベント | 1プレイが終わり、操作できる状態に戻ったとき |
| `StateChanged(State)` | イベント | 状態が変わったとき |
| `PrizeGrabbed` | イベント | 景品をつかんだとき |
| `PrizeMissed` | イベント | 何もつかめなかったとき |
| `PrizeSlipped` | イベント | 運んでいる途中で、景品を落としたとき |
| `PrizeReleased(Rigidbody)` | イベント | 出口に落とすために、景品を離したとき |
| `IsMoving` | プロパティ | クレーンが動いている間は `true` |
| `SetArmPower(float)` | メソッド | アームのパワーを変更する |

</details>

<details>
<summary>主な内部メソッド</summary>

| メソッド | 内容 |
|---|---|
| `Update()` | 現在の状態に応じて、処理を切り替える |
| `ChangeState()` | 状態を変更し、タイマーとイベントを処理する |
| `ReadHorizontal()` / `ReadVertical()` | キーボードと、画面のボタンの入力を合わせて読む |
| `MoveUntilRelease()` | 押している間は移動し、離した瞬間に `true` を返す |
| `Move()` | 初期位置を基準に、範囲を制限して移動する |
| `MoveLiftY()` | `Lift` を目標の高さへ上下させる |
| `MoveArms()` / `ApplyArms()` | アームを、閉じた状態と開いた状態の間で動かす |
| `CaptureStartPose()` | 今の `Lift` と Pivot の姿勢を、閉じた状態として記録する |
| `TryGrab()` | 範囲内の一番近い景品（獲得済みを除く）をつかみ、握力比を計算する |
| `DropPrize()` | つかんでいる景品を離す |
| `MoveToHome()` | 初期位置（X/Z）へ戻る |

</details>

### 6.2 Prize / PrizeGoal

**Prize**

| 項目 | 初期値 | 説明 |
|---|---|---|
| Prize Name | 景品 | 景品の名前 |
| Points | 1 | 獲得したときのポイント |
| Icon | － | 結果の画面に並べる画像（Sprite）。空の景品は、表示されない |

**PrizeGoal**

| 項目 | 初期値 | 説明 |
|---|---|---|
| Prize Tag | `Prize` | 景品のタグ名 |
| Log Rejected | オン | 出口に入ったのに、数えなかった物と、その理由を Console に表示する（確認が終わったら、オフにしてよい） |

| 名前 | 種類 | 内容 |
|---|---|---|
| `PrizeObtained(int points)` | イベント | 景品が出口に入ったとき。引数は、その景品のポイント |
| `PrizeCollected(Prize prize)` | イベント | 景品が出口に入ったとき。引数は、その景品の `Prize`（付いていなければ null） |
| `Score` | プロパティ | この出口で獲得したポイントの合計 |

### 6.3 CraneGameManager

| 項目 | 初期値 | 説明 |
|---|---|---|
| Crane / Goal | － | 参照するオブジェクト |
| Max Plays | 5 | プレイできる回数 |
| Max Prize Wait | 10 | 最後に離した景品が、落ちて止まるのを待つ時間の上限（秒） |
| Result Delay | 1 | 景品が落ちた後、結果の画面を出すまでの間（秒） |
| Title Scene Name | `TitleScene` | 「タイトルへ」で読み込むシーンの名前 |
| Score Text / Plays Text | － | スコア、残り回数の表示 |
| Result Panel / Result Text | － | 結果の画面と、その文章 |
| Prize List Root | － | 獲得した景品の画像を並べる場所（`PrizeList`）。なくてもよい |
| Icon Size | 160 | 景品の画像の大きさ |

| 名前 | 種類 | 内容 |
|---|---|---|
| `GameEnding` | イベント | 最後のプレイが終わり、終了処理に入ったとき |
| `GameEnded` | イベント | 結果の画面が出たとき |
| `Retry()` | メソッド | シーンを読み込み直して、やり直す（ボタンから呼ぶ） |
| `ReturnToTitle()` | メソッド | スタート画面に戻る（ボタンから呼ぶ） |

### 6.4 CraneAudio

`AudioSource` は、スクリプトが自動で作ります。Inspector では、`AudioClip` を設定します。**設定しなかった項目は、音が鳴らないだけで、エラーにはなりません**。

| 項目 | 初期値 | 説明 |
|---|---|---|
| Crane / Goal / Manager | － | 参照するオブジェクト |
| Bgm | － | BGM（ループ） |
| Move Loop | － | クレーンが動いている間の音（ループ） |
| Arm Open / Arm Close | － | アームの開閉 |
| Grab Success / Grab Miss | － | つかんだ／つかめなかった |
| Prize Slip | － | 運搬中に、景品が落ちた |
| Prize Get | － | 景品を獲得した |
| Game Over | － | ゲーム終了 |
| Bgm Volume | 0.4 | BGM の音量 |
| Se Volume | 1 | 効果音の音量 |
| Move Volume | 0.5 | 移動音の音量 |

### 6.5 GetEffect

| 項目 | 初期値 | 説明 |
|---|---|---|
| Goal | － | `PrizeGoal` が付いたオブジェクト |
| Neon Renderers | － | ネオン管の Mesh Renderer（Material `CabinetNeon`）。複数指定できる |
| Cabinet Light | － | 点滅させるライト（`CabinetLight`） |
| Neon Base / Peak Intensity | 3.5 / 8 | ネオン管の、元の値と、光らせたときの値 |
| Light Base / Peak Intensity | 200 / 2000 | ライトの、元の値と、光らせたときの値 |
| Flash Count | 3 | 点滅の回数 |
| On Time / Off Time | 0.12 / 0.12 | 明るい状態を保つ時間、元の状態に戻している時間（秒） |

### 6.6 TitleMenu

| 項目 | 初期値 | 説明 |
|---|---|---|
| Game Scene Name | `GameScene` | 「スタート」で読み込むシーンの名前 |
| Quit Button | － | 「終了」ボタン。スマホと WEB では、自動で隠す |
| How To Panel | － | 「あそびかた」の画面（なくてもよい） |

| メソッド | 内容 |
|---|---|
| `OnStartButton()` | ゲームのシーンを読み込む |
| `ShowHowTo()` / `HideHowTo()` | 「あそびかた」の画面を開く／閉じる |
| `OnQuitButton()` | ゲームを終了する（Editor では、Play を止める） |

### 6.7 HoldButton / TouchControls

**HoldButton**

| 項目 | 初期値 | 説明 |
|---|---|---|
| Axis / Value | Horizontal / 1 | 押している間に出す入力。右ボタン = Horizontal / 1、上ボタン = Vertical / 1 |
| Image | （自動） | ボタンの画像。未設定なら、同じオブジェクトの Image を使う |
| Pressed Sprite | － | 押している間の画像 |
| Disabled Sprite | － | 押せないときの画像（灰色）。未設定なら、`Disabled Color` を重ねる |
| Pressed Scale | 1 | 押している間の大きさ（`Pressed Sprite` がない場合は、0.92 になる） |
| Disabled Color | 灰色 | `Disabled Sprite` がないときの色 |

**TouchControls**

| 項目 | 説明 |
|---|---|
| Crane / Manager | 参照するオブジェクト |
| Right Button / Up Button | 右ボタンと上ボタンの `HoldButton` |
| Hint Text | 説明の文字（なくてもよい） |
| Hide On Desktop | オンにすると、タッチ非対応の環境（パソコンなど）では、ボタンを隠す。初期値はオフ（すべての環境で表示） |

### 6.8 ScreenFrame / SafeArea / CameraFit / GameBootstrap

| スクリプト | 設定 | 説明 |
|---|---|---|
| `ScreenFrame` | Game Camera、Frame（`GameFrame`）、Canvas Scaler、Reference Resolution（1080 × 2340）、Max Aspect（0.5625）、Bar Color（黒） | 画面の形に合わせて、カメラ、UI の枠、Canvas の拡大縮小を、縦長の枠に合わせる。黒帯は、背景用のカメラ（実行時に自動で作る）で塗りつぶす |
| `SafeArea` | なし | 付けた UI の領域を、`Screen.safeArea` に合わせる。向きやウィンドウの大きさが変わったときも、自動で更新する |
| `CameraFit` | Reference Resolution（1080 × 2340） | Awake のときの `Field of View` を、基準の見た目として記録し、画面の縦横比に応じて画角を調整する |
| `GameBootstrap` | なし | `Application.targetFrameRate = 60` を設定する。シーンに置く必要はない |

---

## 7. セットアップ

### 7.1 景品

1. 景品のモデル（`Prize_MiniBox`、`Prize_Can`、`Prize_BigBox`）を、シーンに置き、画像（`PrizeMiniBox` など）を設定した Material を付ける。
2. **Rigidbody** を追加する（`Collision Detection` は `Continuous`）。Box Collider を追加する（モデルの大きさに、自動で合う）。
3. タグ `Prize` を作成して設定する（**未作成だとエラーになる**）。
4. `Prize` スクリプトを、Rigidbody が付いたルートのオブジェクトに付け、名前、ポイント、`Icon`（結果の画面に並べる画像）を設定する。
5. 次の値を設定して、Prefab にする。

| 種類 | モデル | Scale | Mass | Points | Icon |
|---|---|---|---|---|---|
| 軽い景品（ミニ箱） | `Prize_MiniBox` | 0.6 | 1 | 1 | `Icon_MiniBox` |
| ふつうの景品（缶） | `Prize_Can` | 0.6 | 2.5 | 2 | `Icon_Can` |
| 重い景品（ギフト箱） | `Prize_BigBox` | 0.8 | 4.5 | 5 | `Icon_BigBox` |

6. 筐体の中に配置する。取り出し口の真下には、置かない。

### 7.2 クレーン

1. `Lift` に Rigidbody を追加する（`Is Kinematic` にチェック、`Use Gravity` は外す）。
2. アームの各部品に Collider を付ける。
3. `GrabPoint` を、2 本のアームの先端の間に置く。
4. `Crane Controller` の各欄を設定する。開いた状態の値は、アームを開いた状態にして、Pivot の Position / Rotation を入力する。

### 7.3 出口（取り出し口）

1. 初期位置の真下の床に、Cube を置き、`Is Trigger` の Box Collider と `PrizeGoal` を付ける。Box Collider の高さは、**高め**（2 前後）にする。景品が積み重なっても、数えられるようにするためである。
2. 周りに、細い Cube を四方に置いて、**上が開いた箱**の形にする（高さ 1.0 前後、内側の広さ 1.6 × 1.6 以上）。景品が、転がり出ないようにする。
3. 壁の Collider に、跳ねにくい Physic Material（`Bounciness` を 0）を付ける。

### 7.4 ゲーム画面の UI

1. `Canvas` を作り、`Canvas Scaler` を `Scale With Screen Size`（1080 × 2340）にする。
2. `Canvas` の直下に、画面いっぱいの空の UI オブジェクト `GameFrame` を作る。その中に、同じく画面いっぱいの `SafeAreaRoot` を作り、`SafeArea` を付ける。`ScoreText`、`PlaysText`、`TouchControls` は、`SafeAreaRoot` の中に置く。
3. TextMeshPro で、`ScoreText`、`PlaysText`、`ResultText` を作る（初回は **TMP Essentials** をインポートする）。
4. `ResultPanel` を作り、`ResultText`、`PrizeList`、`RetryButton`（「もう一度」）、`TitleButton`（「タイトルへ」）を、縦に並べて置く。
5. `PrizeList` は、空の UI オブジェクトにして、**Horizontal Layout Group**（`Child Alignment` を Middle Center、`Spacing` を 20、`Control Child Size` と `Child Force Expand` は、すべてオフ）を付ける。大きさは、幅 900、高さ 200 が目安である。
6. 空のオブジェクト `GameManager` に `CraneGameManager` を付け、各欄（`Prize List Root` に `PrizeList`）を設定する。
7. ボタンの `On Click` を設定する。

| ボタン | 呼ぶ関数 |
|---|---|
| `RetryButton` | `CraneGameManager.Retry` |
| `TitleButton` | `CraneGameManager.ReturnToTitle` |

> TextMeshPro の標準フォントは、日本語に対応していません。日本語が □ で表示される場合は、日本語フォントの Font Asset を作成してください（Window → TextMeshPro → Font Asset Creator）。Project Settings → TextMeshPro → Settings の `Default Font Asset` に設定すると、新しく作る文字にも自動で適用されます。

### 7.5 スタート画面

1. 新しいシーン `TitleScene` を作り、ゲームのシーンと同じレンダーパイプライン（URP / Built-in）にそろえる。
2. `Canvas`（ゲーム画面と同じ設定）に、`GameFrame`（画面いっぱいの空の UI オブジェクト）を作り、その中に、`TitleText`、`StartButton`、`HowToButton`、`QuitButton` を作る。
3. `HowToPanel` は、画面全体を覆う背景にして、中に、文章の量に合わせて大きさが変わる `Window`（`Vertical Layout Group` と `Content Size Fitter`）を置く。
4. **背景の画像**を設定する（下の手順）。
5. 空のオブジェクト `TitleManager` に `TitleMenu` を付け、`How To Panel`、`Quit Button` を設定する。
6. 空のオブジェクト `ScreenFrame` に `ScreenFrame` を付け、`Frame` に `GameFrame`、`Canvas Scaler` に `Canvas` の `Canvas Scaler` を設定する。
7. 各ボタンの `On Click` に、`TitleMenu` の関数を設定する。

| ボタン | 呼ぶ関数 |
|---|---|
| `StartButton` | `TitleMenu.OnStartButton` |
| `HowToButton` | `TitleMenu.ShowHowTo` |
| 「閉じる」ボタン | `TitleMenu.HideHowTo` |
| `QuitButton` | `TitleMenu.OnQuitButton` |

8. File → Build Profiles を開き、シーンのリスト（Scene List）に、`TitleScene` を **0 番目**、ゲームのシーンを **1 番目**にして追加する。

**背景の画像の設定**

1. 画像（縦長。基準は 1080 × 2340、PNG または JPG）を Unity に取り込み、Inspector で `Texture Type` を **Sprite (2D and UI)**、`Generate Mip Maps` をオフにする。
2. `Canvas` の直下で、`GameFrame` より**前（Hierarchy の上）**に、UI → Image `Background` を作る。
3. `Source Image` に画像を設定し、`Raycast Target` をオフにする。
4. `Aspect Ratio Fitter` を付け、`Aspect Mode` を **Envelope Parent**、`Aspect Ratio` を画像の 幅 ÷ 高さ（1080 × 2340 なら、約 0.4615）にする。画像が引き伸ばされず、画面全体を覆う。
5. 文字やボタンが読みにくい場合は、`Background` の上に、半透明の黒いパネルを重ねる。

`Background` を `GameFrame` の外に置くと、横長のウィンドウでも、黒帯の部分まで、画像が覆います。黒帯を残したい場合は、`GameFrame` の中の、いちばん上に置いてください。

### 7.6 画面のボタン（タッチ・マウス）

1. ボタンの画像（右向き・上向きの矢印、それぞれ「通常」「押している間」「押せない（灰色）」の計 6 枚）を取り込み、`Texture Type` を `Sprite (2D and UI)`、`Alpha Is Transparency` をオン、`Generate Mip Maps` をオフにする。
2. `TouchControls` の直下に、`RightButton`、`UpButton`、`Hint` を作る。
3. 各ボタンは、`Image`（`Source Image` に通常の画像、`Preserve Aspect` オン）と `HoldButton` を付け、`Pressed Sprite` と `Disabled Sprite` を設定する。文字は付けない。
4. `TouchControls` の各欄を設定する。**2 つのボタンは、最初から表示（オン）の状態**にしておく。

| 部品 | アンカー | Pos | 大きさ |
|---|---|---|---|
| `RightButton` | 下・中央 | (-220, 280) | 340 × 340 |
| `UpButton` | 下・中央 | (220, 280) | 340 × 340 |
| `Hint` | 下・中央 | (0, 560) | 1000 × 100 |

### 7.7 画面の枠とカメラ

1. `Canvas` の直下に、画面いっぱいの空の UI オブジェクト `GameFrame` を作る（スタート画面とゲーム画面の両方）。
2. 空のオブジェクト `ScreenFrame` に `ScreenFrame` を付け、`Game Camera`、`Frame`（`GameFrame`）、`Canvas Scaler`、`Reference Resolution`（1080 × 2340）、`Max Aspect`（0.5625）を設定する。
3. Game ビューの解像度を、基準の **1080 × 2340** にして、筐体が見やすくなるよう、`Main Camera` の位置と `Field of View` を調整する。
4. 調整が終わったら、`Main Camera` に `CameraFit` を付ける。
5. Game ビューを **1920 × 1080** にして、左右に黒帯が出ることを確認する。

### 7.8 音

1. 音声ファイルを Project に取り込む（BGM は、ループの継ぎ目が出にくい **OGG か WAV** を推奨）。
2. 空のオブジェクト `AudioManager` に `CraneAudio` を付け、参照と `AudioClip` を設定する。

### 7.9 筐体の見た目（レトロなゲームセンター・ネオン）

**配色**

| 色 | カラーコード |
|---|---|
| 背景（濃い紺） | `#0B0620` |
| 濃い紫 | `#1D1147` |
| マゼンタ | `#FF2BD6` |
| シアン | `#19F0FF` |
| 黄 | `#FFE600` |

**部位ごとの設定**

| 部位 | 設定 |
|---|---|
| カメラの背景 | Solid Color で、`#0B0620` |
| 筐体の中の床 | `Floor_Grid`。`Tiling` は（床の幅 ÷ 2、床の奥行き ÷ 2）が目安 |
| 壁 | `Wall_Stripe`。`Tiling` は（壁の幅 ÷ 2、壁の高さ ÷ 2） |
| 部屋の床 | `Floor_Carpet` |
| 出口 | `Goal_Hazard`。`Tiling` は（2, 2）前後 |
| ネオン管 | 細い Cube。Material `CabinetNeon`：Base Color を黒、`Emission` をオン、Emission Color をマゼンタまたはシアン（Intensity 3.5） |
| 看板 | Quad（縦横比 4 : 1）。Unlit、`Surface Type` は Transparent、`Base Map` は `Sign_CraneGame`。Collider は付けない |
| ガラス | Quad。Unlit の Transparent で、`Base Map` は `Glass_Streaks`。Collider は付けない |
| クレーン本体 | マゼンタ（`#FF2BD6`）、`Smoothness` 0.6 |
| アーム | 銀色（`#C8CCD8`）、`Metallic` 0.7、`Smoothness` 0.7。先端は黄（`#FFE600`） |

**ライト**

| ライト | 設定 |
|---|---|
| Directional Light | 色は `#D8D2FF`、`Intensity` は 1.2、影は `No Shadows` |
| 環境光 | `Source` を Color、色は `#5B4FA0`（暗すぎると、景品が見えない） |
| `CabinetLight`（Point Light） | 筐体の中、景品の少し上、カメラ寄りに置く。色は白、`Intensity` は 200、影は `No Shadows` |

スマホと WEB では、ライトを増やすほど重くなるため、Point Light 1 つと Directional Light 1 つにとどめます。Bloom（光のにじみ）を使う場合は、実機で重くないか確認します。

### 7.10 ゲット演出

1. ゲームシーンに、空のオブジェクト `GetEffect` を作り、`GetEffect` を付ける。
2. `Goal`、`Neon Renderers`（左右のネオン管）、`Cabinet Light` を設定する。
3. 元の値と、光らせたときの値が、Material と Light の設定に合っているか確認する。

### 7.11 入力

入力には `Input.GetAxisRaw` を使っています。新しい Input System を使っている場合は、Project Settings → Player → **Active Input Handling** を **Both** にしてください。

---

## 8. 調整のしかた

### 8.1 景品の難しさ

景品の `Mass` と、アームの `Arm Power` で、つかみやすさが決まります。次は、初期値（`Arm Power` 5、`Off Center Penalty` 0.5、`Grip Randomness` 0.15）での目安です。

| 種類 | つかみやすさ |
|---|---|
| 軽い景品（ミニ箱、Mass 1） | ほぼ確実に運べる |
| ふつうの景品（缶、Mass 2.5） | 中心から少しずれても運べる。大きくずれると、半々で落ちる |
| 重い景品（ギフト箱、Mass 4.5） | **中心を狙えば、8割ほど運べる**。少しずれると、まず落ちる |

- 景品は、開いたアームの幅より大きいと、挟めません。目安は 0.8 以下です。
- 重い景品ほど、高いポイントにすると、駆け引きが生まれます。
- 全部のポイントを 1 にすれば、個数と同じ数え方になります。

### 8.2 難易度

| 調整したいこと | 変更する項目 |
|---|---|
| 全体的に取りやすくする | `Arm Power` を上げる |
| 中心を狙う重要さを上げる | `Off Center Penalty` を上げる |
| 結果を安定させる | `Grip Randomness` を下げる（0 でばらつきなし） |
| つかめる範囲を広げる | `Grab Radius` を上げる |
| プレイ回数を変える | `Max Plays` を変える（結果の画面の画像が収まるよう、`Icon Size` も調整する） |

プレイごとにアームのパワーを変えたい場合は、他のスクリプトから `SetArmPower(float)` を呼びます。

### 8.3 結果の画面を出すまでの時間

| 調整したいこと | 変更する項目 |
|---|---|
| 最後の景品が、落ちるのに時間がかかる | `Max Prize Wait` を長くする |
| 結果が出るまでが、長く感じる | `Result Delay` を短くする |

### 8.4 ゲット演出

| 調整したいこと | 変更する項目 |
|---|---|
| 光が強すぎて、白く飛ぶ | `Neon Peak Intensity` を 5 〜 6 に下げる |
| 点滅の回数を変える | `Flash Count` |
| 点滅の速さを変える | `On Time` / `Off Time`（0.2 前後で、ゆっくりになる） |

---

## 9. 開発状況とロードマップ

### 9.1 実装済み

- [x] 筐体の作成と、レトロなゲームセンター（ネオン）の見た目
- [x] クレーンの横・奥行き移動（離して確定）
- [x] 初期位置を基準にした、移動範囲の制限
- [x] 降下と上昇（頭とアームが一緒に動く）
- [x] アームの開閉（降下しながら開き、下で閉じる）
- [x] 初期位置への帰還と、景品を離す処理
- [x] 景品をつかんで運ぶ処理（アームのパワーと景品の質量で決まる）
- [x] 景品の種類（お菓子の箱・缶。重さとポイント）
- [x] 出口での獲得判定（景品は取り出し口に残る。獲得済みの景品は、つかめない）
- [x] UI（スコア、残りプレイ回数、結果の画面、やり直し）
- [x] 結果の画面に、獲得した景品の画像を並べる
- [x] 最後の景品が落ちるのを待ってから、結果を出す処理
- [x] 効果音と BGM
- [x] ゲット演出（ネオン管とライトの点滅）
- [x] スタート画面（スタート、あそびかた、終了）と、結果の画面からのタイトルへの移動
- [x] 画面のボタン（右・上のボタン、押している間の表示、押せない間の灰色表示）
- [x] セーフエリア、カメラの画角の自動調整、60fps の指定
- [x] 縦長の枠への収め方（横長の画面では、左右に黒帯）
- [x] 終了ボタンを、スマホと WEB で隠す
- [x] Windows でのビルドと、動作確認

### 9.2 今後の予定（案）

- [ ] スタート画面の背景画像（用意中）
- [ ] iPhone / Android / WEB でのビルドと、実機での確認（ボタンの大きさや押しやすさ、処理の重さ）
- [ ] 景品の自動配置（ランダム配置）
- [ ] 音量の設定
- [ ] 難易度の選択
- [ ] 獲得時などの、さらなる演出（パーティクルなど）
- [ ] 残りの効果音、BGM、ボタン画像の、本格的な素材への差し替え
- [ ] アームの動きを、物理演算（HingeJoint のモーター）で行う方式の検討

---

## 10. 既知の注意点

| 事項 | 内容 |
|---|---|
| スクリプトの更新 | イベントでつながっているため、13 本のスクリプトは、同じバージョンで揃える |
| つかむ範囲 | 黄色い球（Gizmo）の中に、景品の中心が入っていないと、つかめない。`Crane` を選択すると、Scene ビューに表示される |
| 降下の深さ | `Down Distance` が足りないと、景品に届かず、何もつかめない |
| 景品の質量 | 質量が大きすぎると、アームのパワーが足りず、必ず途中で落ちる |
| 景品のタグ | 景品の Prefab に、`Prize` タグが付いていないと、獲得として数えられず、つかむこともできない。数えられないときは、`PrizeGoal` の `Log Rejected` で、理由を確認できる |
| 取り出し口 | 景品が残るので、周りに壁がないと、転がり出る。`Goal` の Box Collider が低いと、積み重なった景品が数えられない |
| 画面のボタン | 右と上の2つだけ。位置を行き過ぎると、戻れない（キーボードでは、戻せる） |
| 横長のウィンドウ | 左右に黒帯が出て、縦長の枠に収まる。画面全体を覆うパネルは、黒帯まで覆う |
| 結果が出るまで | 最後に離した景品が、出口に入る（または止まる）まで待つ。出口の外で止まった景品は、数えられない |
| ゲット演出 | ネオン管の Material が、`Emission` オンでないと、光らない。ライトが `Baked` だと、変わらない |
| Play 中の調整 | Pivot や Lift の姿勢は、降下を始める直前の値が基準になる。ただし、Play を止めると、変更は元に戻る |
| Crane 本体の位置 | 移動の基準は Play 開始時の位置。Play 中に変更しても、基準は更新されない |
| 出口付近 | 景品を取り出し口の真下に置くと、開始直後に獲得扱いになる場合がある |
| 親の変形 | 親オブジェクトを回転・拡大縮小していると、移動の向きや距離がずれる |
| シーンの登録 | `TitleScene` とゲームのシーンが、Build Profiles のシーンのリスト（Scene List）に入っていないと、シーンの移動でエラーになる |
| 日本語表示 | TextMeshPro に、日本語フォントの Font Asset が必要 |
| 音（WEB） | ブラウザは、ユーザーが操作するまで、音の再生を制限していることが多い。スタート画面の操作がきっかけになる |

---

## 11. 素材・クレジット

| 種類 | 内容 |
|---|---|
| 効果音（獲得時、`PrizeGet`） | 効果音ラボ（https://soundeffect-lab.info/） |
| その他の効果音・BGM | プログラムで合成した仮素材。外部の音源は使用していない（差し替えた場合は、ここに追記する） |
| 景品の 3D モデル・画像、結果の画面の景品アイコン | プログラムで生成したもの（ミニ箱、缶、ギフト箱） |
| 筐体の画像（床、壁、出口、看板、ガラス） | プログラムで生成した画像 |
| タッチ操作のボタン画像 | プログラムで生成した画像（ピンクの丸に白抜きの矢印。通常、押している間、押せない状態の 3 種類） |
| 画像内の文字 | フォント Poppins（SIL Open Font License） |
| 日本語フォント（TextMeshPro 用） | Google Fonts Sans。ライセンス文書（OFL）は `project/Fonts/OFL.txt` に配置 |
| スタート画面の背景画像 | （未記入：作者、出典、利用条件を記入） |
| 3D モデル（その他） | Unity の標準プリミティブ（Cube、Sphere など） |

素材を差し替えた場合は、ここに配布元と利用条件を追記してください。

**ライセンス**：プロジェクト本体は（未定）。フォントのライセンスは、`project/Fonts/OFL.txt` を参照

---

## 12. 更新履歴

| 日付 | バージョン | 内容 |
|---|---|---|
| 2026-11-16 | v0.1 | 初版作成 |
| 2026-11-18 | v0.2 | 握力比によるつかみ、景品の種類、UI、効果音・BGM を反映。README.md として再構成 |
| 2026-11-20 | v0.3 | スタート画面、タッチ操作（押せない間の灰色表示を含む）、画面サイズへの対応（セーフエリア、カメラ、60fps）、結果の画面を出す前の景品の待機処理を反映 |
| 2026-11-20 | v0.3.1 | Unity のバージョン、日本語フォントとそのライセンス文書、開いた状態の Pivot の値を記入 |
| 2026-12-23 | v1.0.1 | 画面の枠（横長のウィンドウでは、左右に黒帯）、画面のボタンを全環境で表示、筐体と景品の見た目（レトロなネオン、お菓子の箱・缶）、獲得した景品を取り出し口に残す処理、結果の画面に獲得した景品の画像を表示、ゲット演出（ネオン管とライトの点滅）、スタート画面の背景画像を反映。獲得時の効果音（`PrizeGet`）に、効果音ラボのクレジットを追加。画像内の文字のフォント（Poppins）のクレジットを追加 |
