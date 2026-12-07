-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 07, 2026 at 04:50 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `oop`
--

-- --------------------------------------------------------

--
-- Table structure for table `students`
--

CREATE TABLE `students` (
  `StudId` varchar(20) NOT NULL,
  `StudentName` varchar(100) DEFAULT NULL,
  `Subject` varchar(50) DEFAULT NULL,
  `Grade` int(11) DEFAULT NULL,
  `Remarks` varchar(20) DEFAULT NULL,
  `section` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `students`
--

INSERT INTO `students` (`StudId`, `StudentName`, `Subject`, `Grade`, `Remarks`, `section`) VALUES
('25-0187', 'Joshnie', 'OOP', 90, 'Passed', 'SBIT-2E'),
('ST-16515', 'Sheila Alvarez', 'Filipino', 85, 'Passed', 'SBIT2D'),
('ST-19119', 'Victor Mack', 'Filipino', 94, 'Passed', 'SBIT2E'),
('ST-20358', 'Holly Lyons', 'Math', 93, 'Passed', 'SBIT2C'),
('ST-23770', 'Opal Matthews', 'Filipino', 72, 'Failed', 'SBIT2A'),
('ST-28454', 'Blanche Hawkin', 'Filipino', 81, 'Passed', 'SBIT2B'),
('ST-30351', 'Jeff Mcgee', 'Filipino', 94, 'Passed', 'SBIT2C');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `students`
--
ALTER TABLE `students`
  ADD PRIMARY KEY (`StudId`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
