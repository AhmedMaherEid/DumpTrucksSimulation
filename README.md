# 🚚 Sand Loading & Transportation Simulation (C# Console Application)

This repository contains a **discrete-event simulation** written in C#, modeling the operation of a sand-transport system involving:

- Trucks  
- Loaders  
- Scalers  
- Random event durations  
- Total time and cost estimation  
- Fine calculation for exceeding a project deadline  

The simulation evaluates how long the process takes, how many resources are busy at each time step, and the total operational cost.

---

## 📌 Purpose of the Simulation

This project simulates the workflow of loading and transporting sand using a limited fleet of trucks, loaders, and scalers. It provides insights into:

- Total project duration
- Resource usage and bottlenecks
- Idle vs busy time of trucks, loaders, and scalers
- Overall project costs
- Whether the project exceeds the planned duration and incurs fines

---

## 🧠 How the Simulation Works

The system uses a **priority event list** where each event is represented as:

```
{ eventType, time }
```

### Event Types
| Event | Description |
|-------|-------------|
| `1` | Truck finishes loading |
| `2` | Truck finishes scaling |
| `3` | Truck returns from trip |

Random time ranges determine the durations:

- **Loading:** 5 / 10 / 15 minutes
- **Scaling:** 12 or 16 minutes
- **Travelling:** 40 / 60 / 80 / 100 minutes

Events are processed chronologically until sand is finished and all trucks stop circulating.

---

## 🔧 User Inputs
The program prompts for:

- Number of trucks
- Truck capacity
- Number of loaders
- Number of scalers
- Total sand amount
- Cost per truck/loader/scaler per day
- Project duration (days)
- Fine per extra day

---

## 📊 Simulation Variables

- `loadingQueue` → Trucks waiting to be loaded  
- `busyLoaders` → Loaders currently loading  
- `scalingQueue` → Trucks waiting for scaling  
- `busyScalers` → Scalers currently scaling  
- `travellingTrucks` → Trucks out on the trip  
- `sandAmount` → Remaining sand  
- `clock` → Simulation time (minutes)  
- `Events` → Priority event list  

---

## 📈 Output
The program prints updates after every event:

```
Clock: <minutes>
Loading Queue: <count>
Busy Loaders: <count>
Scaling Queue: <count>
Busy Scalers: <count>
Travelling Trucks: <count>
Remaining Sand: <value>
```

Final summary:
- Total time (days)
- Truck, loader, scaler costs
- Total fine
- Grand total cost

---

## 📂 Project Structure

```
/SandSimulation
    Program.cs      # Main simulation engine
    README.md       # Documentation
```

---

## ▶️ How to Run
1. Clone the repository:
```bash
git clone https://github.com/your-username/sand-simulation.git
```
2. Run the project:
```bash
dotnet run
```
3. Enter the required inputs in the console.

---

## 🛠 Technologies
- C#
- .NET Console Application

---

## 🚀 Future Improvements
- GUI visualization dashboard
- Priority queue optimization (min-heap)
- Statistical analysis & charts
- Multiple simulation runs (Monte Carlo)

---

