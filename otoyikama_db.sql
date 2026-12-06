-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Anamakine: 127.0.0.1:3306
-- Üretim Zamanı: 06 Ara 2026, 11:40:02
-- Sunucu sürümü: 8.4.7
-- PHP Sürümü: 8.3.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Veritabanı: `otoyikama_db`
--

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `islemler`
--

DROP TABLE IF EXISTS `islemler`;
CREATE TABLE IF NOT EXISTS `islemler` (
  `IslemID` int NOT NULL AUTO_INCREMENT,
  `MusteriID` int DEFAULT NULL,
  `YikamaTuru` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Ucret` decimal(10,2) DEFAULT NULL,
  `Durum` varchar(30) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Tarih` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`IslemID`),
  KEY `MusteriID` (`MusteriID`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `musteriler`
--

DROP TABLE IF EXISTS `musteriler`;
CREATE TABLE IF NOT EXISTS `musteriler` (
  `MusteriID` int NOT NULL AUTO_INCREMENT,
  `AdSoyad` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Telefon` varchar(15) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Plaka` varchar(15) COLLATE utf8mb4_unicode_ci NOT NULL,
  `AracTipi` varchar(30) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`MusteriID`),
  UNIQUE KEY `Plaka` (`Plaka`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `personeller`
--

DROP TABLE IF EXISTS `personeller`;
CREATE TABLE IF NOT EXISTS `personeller` (
  `PersonelID` int NOT NULL AUTO_INCREMENT,
  `KullaniciAdi` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Sifre` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `AdSoyad` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`PersonelID`),
  UNIQUE KEY `KullaniciAdi` (`KullaniciAdi`)
) ENGINE=MyISAM AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `personeller`
--

INSERT INTO `personeller` (`PersonelID`, `KullaniciAdi`, `Sifre`, `AdSoyad`) VALUES
(1, 'admin', '1234', 'Sistem Yöneticisi');
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
