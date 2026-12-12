# Candy Catcher

A 2D candy catching game developed using Unity and C#.

<img width="907" height="452" alt="game 4" src="https://github.com/user-attachments/assets/9a6d6f48-5e54-4791-925b-c24f02e26e32" />

## ゲーム概要 | Game Overview

UnityとC#を使用して制作した2Dアクションゲームです。

プレイヤーはキャラクターを左右に操作し、
上から落ちてくるキャンディーをキャッチします。

キャンディーをキャッチするとスコアが増加し、
取り逃すとライフが減少します。
ライフが0になるとゲームオーバーになります。

Candy Catcher is a 2D casual action game developed
using Unity and C#. Players move horizontally to
catch falling candies and achieve a high score
before losing all three lives.

## 使用技術 | Technologies

- Unity
- C#
- Rigidbody2D / Collider2D
- TextMeshPro
- Coroutine
- Unity UI
- AudioSource
- Git / GitHub

## 操作方法 | Controls

| 操作 | キー |
|---|---|
| 左移動 / Move Left | A / Left Arrow |
| 右移動 / Move Right | D / Right Arrow |

## 実装した主な機能 | Main Features

- プレイヤーの左右移動 (Player Movement)
- 移動範囲の制限 (Movement Boundary)
- キャンディーのランダム生成 (Random Spawning)
- 当たり判定 (Collision Detection)
- スコア管理 (Score Management)
- 3つのライフ管理 (Life System)
- ゲームオーバー処理 (Game Over System)
- リスタート機能 (Restart System)
- スタートメニュー (Main Menu)
- 効果音の再生 (Sound Effects)

## クラス設計・プログラム構成 | C# Architecture

各スクリプトの役割を分け、
ゲームの進行やオブジェクトの管理を行っています。

### クラス構成図 | Architecture Diagram

```mermaid
graph TD
    Menu[MainMenuController] -->|Load Game Scene| Game[GameManager]

    Spawner[CandySpwan] -->|Instantiate| Candy[CandyScript]

    Player[PlayerController] -->|Collision| Candy

    Candy -->|IncreaseScore| Game
    Candy -->|DecreaseLife| Game

    Game -->|StopSpawning| Spawner
    Game -->|Disable Movement| Player

    Game -->|Update| UI[Score and Lives UI]
    Game -->|Show| GameOver[Game Over Panel]

    style Menu fill:#374151,color:#fff
    style Player fill:#2563eb,color:#fff
    style Spawner fill:#7c3aed,color:#fff
    style Candy fill:#db2777,color:#fff
    style Game fill:#15803d,color:#fff
    style UI fill:#374151,color:#fff
    style GameOver fill:#dc2626,color:#fff
```

### クラスの役割 | Class Responsibilities

| クラス名 | 主な役割 |
|---|---|
| PlayerController | プレイヤーの移動・移動範囲の制限 |
| CandySpwan | キャンディーのランダム生成・生成停止 |
| CandyScript | 当たり判定・取得処理・効果音 |
| GameManager | スコア・ライフ・ゲーム進行管理 |
| MainMenuController | ゲーム開始・終了処理 |

### 活用したプログラミング技術

- オブジェクト指向プログラミング (OOP)
- コルーチン (Coroutine)
- Singletonパターン
- ランダム生成 (Random Generation)
- 当たり判定 (Collision Detection)
- UIの動的更新 (Dynamic UI Update)
- シーン管理 (Scene Management)
- オーディオ管理 (Audio Management)

### ソースコード | Source Code

[View C# Source Code](./Assets/Scripts)

## 工夫した点 | Technical Highlights

### 1. ランダム生成システム

Random.RangeとCoroutineを使用し、
キャンディーの種類と生成位置をランダムに設定しました。

### 2. ゲーム進行管理

GameManagerでスコアとライフを管理し、
ライフが0になった場合はゲームオーバー画面を表示します。

### 3. ゲームオーバー時の制御

ゲームオーバー時にキャンディーの生成を停止し、
プレイヤーの移動を無効にする処理を実装しました。

### 4. 効果音の実装

キャンディーの取得時と取り逃した時に
異なる効果音を再生することで、
プレイヤーへのフィードバックを実装しました。

## 学習内容・制作経験 | Development Experience

本作品の制作を通して、UnityとC#を使用した
2Dゲームの基本的な開発方法を学びました。

特に、コルーチンによるオブジェクト生成、
当たり判定、スコア管理、UI更新、
ゲームの状態管理について理解を深めました。

## ゲーム画面 | Screenshots

### Main Menu
<img width="1022" height="457" alt="candy main menu" src="https://github.com/user-attachments/assets/fee6ceae-7ec4-4725-a574-c832e96f7844" />

### Gameplay
<img width="910" height="457" alt="candy 1" src="https://github.com/user-attachments/assets/fec1fb4e-ae74-4b46-8ddf-23069d03d938" />
### Game Over

<img width="907" height="457" alt="candy game over" src="https://github.com/user-attachments/assets/e34bfcda-9947-4ce5-bbde-e7478ac151a7" />

## ポートフォリオ | Portfolio

https://praveennegi1308.carrd.co/

## 制作者 | Developer

Praveen Negi

Game Programmer

Unity / C# / Unreal Engine / C++
