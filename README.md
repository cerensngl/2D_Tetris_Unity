TR
# 2D Tetris Oyunu

Bu proje, Unity oyun motoru kullanılarak geliştirilmiş klasik 2D Tetris oyunudur. Oyunda amaç, yukarıdan gelen blokları doğru şekilde yerleştirerek yatay satırları tamamlamak ve mümkün olduğunca yüksek skor elde etmektir.

## Oyun Hakkında

Bu Tetris oyunu temel Tetris mantığı üzerine kurulmuştur. Bloklar sahneye rastgele gelir, oyuncu blokları hareket ettirip döndürebilir ve tamamlanan satırlar yok olur. Oyun, Unity 2D sistemi kullanılarak geliştirilmiştir.

## Özellikler

* 2D Tetris oynanışı
* Rastgele şekil oluşturma
* Blokları sağa, sola ve aşağı hareket ettirme
* Blok döndürme sistemi
* Satır tamamlama ve temizleme
* Skor sistemi
* Oyun bitiş kontrolü
* Unity üzerinden düzenlenebilir oyun alanı

## Kullanılan Teknolojiler

* Unity
* C#
* 2D Sprite sistemi
* Prefab yapısı

## Proje Yapısı

Projede temel olarak aşağıdaki scriptler kullanılmaktadır:

* `GameManager.cs`
  Oyunun genel akışını kontrol eder.

* `BoardManager.cs`
  Oyun alanını, dolu kareleri ve satır temizleme işlemlerini yönetir.

* `ShapeManager.cs`
  Tetris şekillerinin hareket ve dönüş kontrollerini sağlar.

* `SpawnerManager.cs`
  Yeni şekillerin sahneye gelmesini sağlar.

## Kontroller

| Tuş           | Görev                      |
| ------------- | -------------------------- |
| Sol Ok / A    | Bloğu sola hareket ettirir |
| Sağ Ok / D    | Bloğu sağa hareket ettirir |
| Aşağı Ok / S  | Bloğu aşağı hızlandırır    |
| Yukarı Ok / W | Bloğu döndürür             |

## Nasıl Çalıştırılır?

1. Unity Hub üzerinden projeyi açın.
2. Projenin Unity sürümünün uyumlu olduğundan emin olun.
3. Ana sahneyi açın.
4. Gerekli prefab ve script bağlantılarının Unity Inspector üzerinden atanmış olduğundan emin olun.
5. Play butonuna basarak oyunu başlatın.

## Oynanış

Oyuncu, yukarıdan gelen blokları kontrol ederek onları oyun alanına düzgün şekilde yerleştirmeye çalışır. Bir satır tamamen dolduğunda o satır temizlenir ve oyuncu puan kazanır. Bloklar oyun alanının üst kısmına kadar birikirse oyun sona erer.

## Amaç

Bu projenin amacı, Unity ve C# kullanarak temel oyun geliştirme mantığını öğrenmek ve klasik Tetris oyununu 2D olarak çalışır hale getirmektir.

## Geliştirici

Bu proje eğitim ve öğrenme amacıyla geliştirilmiştir.


ENG
# 2D Tetris Game

This project is a classic 2D Tetris game developed using the Unity game engine. The goal of the game is to place the falling blocks correctly, complete horizontal lines, and achieve the highest possible score.

## About the Game

This Tetris game is built on the basic logic of the classic Tetris game. Blocks appear randomly, the player can move and rotate them, and completed lines are cleared. The game was developed using Unity's 2D system.

## Features

* 2D Tetris gameplay
* Random shape spawning
* Move blocks left, right, and down
* Block rotation system
* Line completion and clearing
* Score system
* Game over control
* Editable game area through Unity

## Technologies Used

* Unity
* C#
* 2D Sprite system
* Prefab structure

## Project Structure

The project mainly uses the following scripts:

* `GameManager.cs`  
  Controls the general flow of the game.

* `BoardManager.cs`  
  Manages the game board, occupied cells, and line-clearing operations.

* `ShapeManager.cs`  
  Handles the movement and rotation controls of the Tetris shapes.

* `SpawnerManager.cs`  
  Spawns new shapes into the scene.

## Controls

| Key | Action |
| --- | --- |
| Left Arrow / A | Moves the block left |
| Right Arrow / D | Moves the block right |
| Down Arrow / S | Speeds up the block downward |
| Up Arrow / W | Rotates the block |

## How to Run

1. Open the project using Unity Hub.
2. Make sure the Unity version is compatible with the project.
3. Open the main scene.
4. Make sure the required prefabs and script references are assigned in the Unity Inspector.
5. Press the Play button to start the game.

## Gameplay

The player controls the falling blocks and tries to place them properly on the game board. When a row is completely filled, that row is cleared and the player earns points. If the blocks stack up to the top of the board, the game ends.

## Purpose

The purpose of this project is to learn basic game development logic using Unity and C# by creating a functional 2D version of the classic Tetris game.

## Developer

This project was developed for educational and learning purposes.
