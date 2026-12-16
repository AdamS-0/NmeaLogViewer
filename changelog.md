# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Fixed

### Changed

### Added


## [0.13.0] 2026-12-16

### Added
- zoom in/out on selected plot with mouse wheel
- moving of plot with LMB
- auto switch of datetime format to "yyyy.MM.dd HH:mm:ss.fff" when detected more than one day in timestamps


## [0.12.1] 2026-12-15

### Fixed
- data calculation and drawing optimization


## [0.12.0] 2026-12-13

### Added
Added timestamp from ZDA/GGA as GridX labels
Added aligning timestamps on GridX to incremental by 1, 2, 5, 10, 15, 30 seconds/minutes
Added variable number of gridMinorDots to full parts of gridMajor dot width

## [0.11.0] 2026-12-09

### Fixed
- scrolling as moving and resizing on horizontal (with LShift = move, LShift + LCtrl = zoom)
- splitter bar on main window

### Changed
- hist color
- updated VisBox library

### Added
- more information to README.md


## [0.10.0] 2026-12-07

### Changed
- redefined horizontal PlotCursor per PlotEx
- render mechanism, now renders when there was a request, but not too often
- VisBox library to v0.8.0, which supports now more optimized redrawing
- small changes to speed up loading large files
- LogView design, now Status output log is re sizable at first instead of Regex part 

### Added
- diffPlot which shows difference between data samples y[i] - y[i-1]
- label with last render time
- tooltips for LogView window
- continuous refreshing checkbox in LogView window


## [0.9.0] 2026-12-02

### Added
- histogram with activated via checkbox
- statistics calculation activated via checkbox
- PlotCursor of mean value (pink horizontal line on both his & main plots)


## [0.8.0] 2026-12-01

### Fixed
- csv generation of unselected regexes

### Added
- initial directory for csv export
- basic vertical cursor for all Plots in one LogView
- bottom toolbar for PlotCursor settings
- horizontal PlotCursor for each Plot
- bounding PlotCursor to nearest data point on current Plot
- more precise zoom in/out using PlotCursor


## [0.7.0] 2026-11-29

### Added
- checkbox for multiple checks of NMEA line with different regexes
- Dictionary for values other than numbers & code cleaning
- process stage control & visualization
- Helpers module with all static functions
- countUniqueNme function
- Processing partial class
- "Sync data" button color change when new log/regexes were proceeded in main window


## [0.6.3] 2026-11-28

### Fixed
- double paint on "Show data" button click

### Changed
- main GUI
- plot style in LogView
- startup configuration of Plots
- default regex

### Added
- "Export as NMEA/CSV"
- check for zero-length file path


## [0.6.2] 2026-11-22

### Changed
- LogView GUI

### Added
- Plot title


## [0.6.1] 2026-11-07

### Fixed
- LogView's line number limits & data set

### Added
- NMEA skip validation checkbox to MainForm


## [0.6.0] 2026-10-11

### Added
- child checking in Data Selector
- filename to Log View window title bar
- scrolling to newest in Status view
- few tooltips
- icon


## [0.5.1] 2026-10-10

### Fixed
- scrolling in LogView

### Changed
- gridY.label's format


## [0.5.0] 2026-10-05

### Fixed
- plotting charts after checking

### Changed
- LogView gui

### Added
- small fixes to improve log processing
- scrolling of charts


## [0.4.0] 2026-10-04

### Added
- Init commit
