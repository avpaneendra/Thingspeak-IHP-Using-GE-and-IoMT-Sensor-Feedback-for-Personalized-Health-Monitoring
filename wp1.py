import csv
import time
import datetime
import random
import requests

# Constants
API_URL = "https://api.thingspeak.com/update?api_key=1FZ7421O3T5LTQT3"
CSV_FILE = "patient1_environment_data.csv"
START_TIME = datetime.datetime(2025, 7, 13, 0, 0, 0)
END_TIME = datetime.datetime.now()
TIME_GAP_SECONDS = 5

# Initialize timestamp
current_time = START_TIME

# Prepare CSV
with open(CSV_FILE, mode='w', newline='') as file:
    writer = csv.writer(file)
    # Header
    writer.writerow([
        "timestamp", "IR_TEMP(MLX90614)", "ECG(AD8232)", "AIRWAY(MPX5010DP)",
        "HEARTBEAT(KY-039)", "CO(MQ135)", "TEMP(DHT22)", "HUMIDITY(DHT22)", "DUST(GP2Y1010AU0F)"
    ])

    # Loop through time until END_TIME
    while current_time <= END_TIME:
        # Fever simulation: higher temps at the start, normalize later
        hours_since_start = (current_time - START_TIME).total_seconds() / 3600
        if hours_since_start < 1:
            ir_temp = round(random.uniform(38.0, 39.5), 1)
        elif hours_since_start < 3:
            ir_temp = round(random.uniform(37.0, 38.0), 1)
        else:
            ir_temp = round(random.uniform(36.5, 37.2), 1)

        # Generate random but realistic values
        ecg = round(random.uniform(0.3, 1.2), 2)
        airway_pressure = round(random.uniform(90, 110), 1)
        heartbeat = random.randint(70, 100)
        co = round(random.uniform(5, 30), 1)  # ppm
        temp = round(ir_temp - 0.3, 1)  # approximate body temp
        humidity = round(random.uniform(40, 60), 1)
        dust = round(random.uniform(0.05, 0.25), 3)

        # Save to CSV
        writer.writerow([
            current_time.strftime('%Y-%m-%d %H:%M:%S'), ir_temp, ecg,
            airway_pressure, heartbeat, co, temp, humidity, dust
        ])

        # Send to ThingSpeak
        payload = {
            "field1": ir_temp,
            "field2": ecg,
            "field3": airway_pressure,
            "field4": heartbeat,
            "field5": co,
            "field6": temp,
            "field7": humidity,
            "field8": dust,
            "elevation": 900,
            "status": "PAT1"
        }

        try:
            response = requests.get(API_URL, params=payload)
            print(f"[{current_time}] Uploaded: Status {response.status_code}")
        except Exception as e:
            print(f"Error sending data: {e}")

        # Increment time and wait
        current_time += datetime.timedelta(seconds=TIME_GAP_SECONDS)
        time.sleep(0.2)  # To prevent a very long execution delay during testing

print(f"? Data saved to {CSV_FILE}")

