The data was used to do this project: https://s3.amazonaws.com/tripdata/2019-citibike-tripdata.zip

Query 1: Which stations have the most unpredictable usage throughout the day?

This analysis aims to identify bike stations whose usage patterns are the least
dependent on the time of day. For each station, all rides are grouped according 
to their starting hour, creating an hourly distribution of activity across the 
24-hour day. Based on this distribution, the relative frequency of rides 
occurring at each hour is computed and interpreted as a probability. To quantify 
how strongly station usage depends on time, Shannon entropy is calculated for 
each station using these hourly probabilities. Stations whose rides are 
concentrated in a small number of hours exhibit low entropy, indicating 
predictable, time-dependent usage patterns typical of commuter behavior. 
In contrast, stations with rides evenly distributed across many hours produce 
high entropy values, meaning that the time of day provides little information 
about when rides occur. Such stations are therefore considered to have 
unpredictable usage patterns. To ensure reliable results, stations with very 
low ride counts are excluded from the analysis. The stations are then ranked 
by entropy, allowing the identification of locations with the most 
time-independent and irregular usage behavior.



Query 2: Which start–end station pairs form the strongest travel corridors?

This analysis identifies the strongest travel corridors within the bike-sharing 
network by examining how frequently specific pairs of start and end stations 
are connected by trips. All rides are grouped using a composite key consisting 
of both the starting and ending station identifiers, ensuring that each group 
represents a unique directional connection between two stations. For each 
station pair, the total number of trips is counted to measure the strength 
of the connection. Weak connections with very low trip counts are excluded to 
reduce noise and focus on meaningful travel patterns. The remaining station 
pairs are then ranked in descending order based on trip frequency. Pairs with 
the highest counts represent the most significant travel corridors, reflecting 
common commuting routes or popular movement paths within the city.


Query 3: Which days had abnormally high or low ride counts compared to the weekday average?

This analysis detects days with unusually high or low ride activity by comparing 
each day’s total number of rides to the typical activity level for the same 
weekday. First, all rides are aggregated by calendar date to compute the daily 
ride count, while also recording the corresponding day of the week. Next, an 
average ride count is calculated separately for each weekday (Monday through 
Sunday), establishing a baseline that accounts for regular weekly patterns. Each 
individual day is then compared to its weekday baseline by computing the 
deviation between the observed ride count and the average for that weekday. Days 
whose ride counts differ significantly from the baseline—exceeding a predefined 
relative threshold—are classified as abnormal. These abnormal days may indicate 
external influences such as weather conditions, public events, holidays, or 
system disruptions. The results are ranked by the magnitude of deviation, 
highlighting the most significant anomalies in daily bike usage.



Query 4: Are long trips geographically concentrated around specific stations?

This analysis examines whether unusually long bike trips are spatially 
concentrated around specific stations. First, all trip durations are ordered 
to determine a threshold corresponding to the longest trips in the dataset, 
defined here as the top ten percent of ride durations. Trips exceeding this 
threshold are classified as long trips and selected for further analysis. 
These long trips are then grouped by their starting station, allowing the 
number of long trips originating from each station to be counted. By ranking 
stations according to the frequency of long trips, the analysis reveals 
whether extended rides tend to originate from particular geographic locations 
rather than being evenly distributed across the network. A strong 
concentration of long trips around specific stations may indicate tourist 
areas, recreational zones, or locations distant from the city center, whereas 
a more uniform distribution would suggest that long trips are not strongly 
location-dependent.



Query 5: Which user group shows more consistent trip durations?

This analysis compares the consistency of trip durations between different 
user groups by examining how much individual trip lengths vary within each 
group. Trips are first grouped according to user type, such as subscribers 
and casual users. For each group, the average trip duration is computed, 
providing a baseline measure of typical ride length. To assess consistency, 
the variance of trip durations is calculated by measuring how strongly 
individual trips deviate from the group’s average duration. The square root 
of this variance, known as the standard deviation, is then used as a 
quantitative measure of variability. User groups with lower standard 
deviation values exhibit more consistent riding behavior, as their trip 
durations tend to cluster closely around the average. Conversely, higher 
variability indicates less predictable and more diverse usage patterns. 
The results allow direct comparison of behavioral stability between 
different user groups.

