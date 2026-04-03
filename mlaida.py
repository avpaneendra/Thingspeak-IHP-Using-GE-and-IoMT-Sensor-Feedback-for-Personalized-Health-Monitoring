# -*- coding: utf-8 -*-
"""
ML-AIDA: Machine Learning–Driven Adaptive IoMT Data Aggregation
Algorithm 1 Implementation
"""

import numpy as np
import pandas as pd
from sklearn.preprocessing import MinMaxScaler
from sklearn.linear_model import LinearRegression
from sklearn.metrics import mean_squared_error

# -----------------------------
# 1. Load Dataset
# -----------------------------
data = pd.read_csv("iomt_eeg_dataset.csv")

# -----------------------------
# 2. Feature & Target Selection
# -----------------------------
feature_columns = [
    "Systolic_BP",
    "Diastolic_BP",
    "Body_Temperature",
    "SpO2",
    "Respiratory_Rate",
    "EEG_Delta",
    "EEG_Theta",
    "EEG_Alpha",
    "EEG_Beta",
    "EEG_Gamma"
]

X = data[feature_columns].values
y = data["Heart_Rate"].values

# -----------------------------
# 3. Preprocessing (Normalization)
# -----------------------------
scaler = MinMaxScaler()
X_scaled = scaler.fit_transform(X)

# -----------------------------
# 4. Initialize Feature Weights
# -----------------------------
num_features = X_scaled.shape[1]
W = np.ones(num_features) / num_features   # Equal initial weights

learning_rate = 0.05
aggregated_profiles = []
predictions = []

# -----------------------------
# 5. ML Model
# -----------------------------
model = LinearRegression()

# -----------------------------
# 6. ML-AIDA Algorithm Loop
# -----------------------------
for i in range(len(X_scaled)):
    
    Xi = X_scaled[i]
    
    # Step 4: Relevance Score (absolute correlation proxy)
    Ri = np.abs(Xi)
    
    # Step 5: Adaptive Aggregation
    Ai = W * Ri
    aggregated_profiles.append(Ai)
    
    # Train model incrementally
    model.fit(X_scaled[:i+1], y[:i+1])
    
    # Step 6: Prediction
    y_hat = model.predict([Xi])[0]
    predictions.append(y_hat)
    
    # Step 7: Prediction Error
    error = y[i] - y_hat
    
    # Step 8: Update Feature Weights
    W = W + learning_rate * error * Ri
    W = np.maximum(W, 0)           # No negative weights
    W = W / np.sum(W)              # Normalize weights

# -----------------------------
# 7. Performance Evaluation
# -----------------------------
mse = mean_squared_error(y, predictions)
rmse = np.sqrt(mse)

# -----------------------------
# 8. Output
# -----------------------------
print("ML-AIDA Algorithm Execution Completed")
print("-------------------------------------")
print(f"MSE  : {mse:.4f}")
print(f"RMSE : {rmse:.4f}")
print("\nFinal Feature Weights:")
for f, w in zip(feature_columns, W):
    print(f"{f:20s} : {w:.4f}")

# Convert aggregated profiles to DataFrame
aggregated_df = pd.DataFrame(
    aggregated_profiles,
    columns=[f"Agg_{f}" for f in feature_columns]
)

aggregated_df["Predicted_Heart_Rate"] = predictions
aggregated_df.to_csv("ml_aida_aggregated_output.csv", index=False)

print("\nAggregated profiles saved as: ml_aida_aggregated_output.csv")
