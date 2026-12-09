# NmeaLogViewer
Simple log viewer, which visualize data based on regex defined messages 

# Main window
Main window consist of log input textbox (drag&drop log file), regex `Preview` and `Regexes` input textbox and `Status output`.\
An example of window after processing log:\
![NmeaLogView: Main window](imgs/img_main_window.jpg)

# Usage of regexes
Thus each NMEA line can be described with regex named pattern, NmeaLogViewer was optimized to look for specified NMEA sentences and aggregate them into arrays.\
Each line in `Regexes` represents one NMEA sentence to be found. Main format can be described as follows:\
{NAME}<={PATTERN}\
where:\
NAME - unique name, which have to be present in NMEA sentence, like `$GPGGA`\
PATTERN - regex pattern

Basic regex for GGA message:\
```$GPGGA<=\$GPGGA,(?<Utc>.*?),(?<Lat>.*?),N,(?<Lon>.*?),E,(?<Fix>.*?),(?<Sat>.*?),(?<Dop>.*?),(?<Height>.*?),M,(?<Geo>.*?),.*?\*```

## Regexes in LogView window
Regex pattern uses named groups to organize data from log file. These names are used in chart titles:\
![NmeaLogView: Basic LogView window](imgs/img_logView_basic.jpg)

LogView window allows synchronization of dataset with main window. After successful synchronization, `Data selector` will present possible NMEA sentences with number of elements for each named groups (or arrays).

## Maneuvering on LogView

To move/zoom charts just use MouseWheel or ScrollBars. To:
- MOVE horizontally use `LShift`, and to
- ZOOM horizontally use `LShift + LCtrl`

# Histogram, basic statistic & cursors

NmeaLogViewer includes VisBox, which provide wide range of features, like Cursors. These one, seen as vertical and horizontal red line, can be bounded to dataset on four different ways:\
1. NONE - no bounding
2. TO_NEAREST_1D_X - bound to nearest point in dataset to mouse pointer (cursor) horizontally
3. TO_NEAREST_1D_Y - bound to nearest point in dataset to mouse pointer (cursor) vertically
4. TO_NEAREST_2D - bound to nearest point in dataset to mouse pointer (cursor) in both directions

This parameter can be changed on the bottom of LogView window. On the right there is current reading of pointed dataset, where first dims presents line number in log file, and second one value readed from chart.

An example with usage of cursor, markers, hist and statistics was shown below:\
![NmeaLogView: LogView with more options](imgs/img_logView_hist_stats_cursor.jpg)

Mean value was marked as pinky horizontal cursor on each chart independently.\
For each option was added simple help as tool tip, which activates by entering mouse pointer on it.
