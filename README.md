# DLMS/COSEM Client & Server Simulator

A .NET Framework 4.7.2 Windows Forms solution implementing a **DLMS/COSEM Client** (`DlmsClientApp`) and **DLMS/COSEM Meter Server Simulator** (`DlmsServerSimulator`) powered by **Gurux.DLMS**, supporting both **Ethernet (TCP/IP Wrapper)** and **Serial (HDLC)**.

---

## Brief Overview of DLMS/COSEM

**DLMS** (*Device Language Message Specification*) and **COSEM** (*Companion Specification for Energy Metering*) together form the international **IEC 62056** standard for smart utility metering (electricity, water, gas, and heat).

- **Object-Oriented Data Model**: Every meter exposes its data and functions as **COSEM Objects**, identified by a **Class ID** (e.g., `1` = Data, `3` = Register, `8` = Clock, `7` = ProfileGeneric) and a standardized 6-byte **OBIS Code**.
- **Attributes & Methods**:
  - `Attribute 1`: Logical Name (the OBIS Code)
  - `Attribute 2`: Value (e.g., voltage, energy, clock time)
  - `Attribute 3`: Scaler & Unit (for `Register` objects)
- **OBIS Code Structure (`A.B.C.D.E.F`)** — e.g. `1.0.32.7.0.255` (Voltage L1):

| Position | Example | Meaning |
| :--- | :--- | :--- |
| **A** (Media) | `1` | `0` = Abstract/General, `1` = Electricity, `7` = Gas, `8` = Water |
| **B** (Channel) | `0` | Measurement / communication channel (`0` = default) |
| **C** (Physical Value) | `32` | `32` = Voltage L1, `52` = Voltage L2, `72` = Voltage L3, `31` = Current L1, `1` = Active Power +A |
| **D** (Processing) | `7` | `7` = Instantaneous, `8` = Time integral (energy), `6` = Maximum demand |
| **E** (Tariff) | `0` | `0` = Total, `1..4` = Tariff T1–T4 |
| **F** (Billing Period) | `255` | `255` = Current value, `0..254` = Historical billing periods |

- **Discovery**: Because different meter brands and models implement different subsets of objects, a client uses **Get Association View** (`0.0.40.0.0.255`) to retrieve the list of objects supported by a meter.
- **Transport Profiles**:
  - **Ethernet (`InterfaceType.WRAPPER`)**: Uses TCP/IP with an 8-byte wrapper header (`AARQ/AARE` & `RLRQ/RLRE`).
  - **Serial (`InterfaceType.HDLC`)**: Uses RS-232 / RS-485 / Optical Probe framing (`SNRM/UA` → `AARQ/AARE` → `RLRQ/RLRE` → `DISC`).

---

## Project Structure

- `DlmsSolution.sln` — Visual Studio / .NET SDK solution
- `DlmsServerSimulator/` — Simulated DLMS/COSEM meter server (WinForms)
- `DlmsClientApp/` — DLMS/COSEM client application (WinForms)
- `run_orPublishServerApp.bat` — Menu script to **Build & Run** or **Publish x86** the server
- `run_orPublishClientApp.bat` — Menu script to **Build & Run** or **Publish x86** the client

---

## Features

### DLMS Server Simulator (`DlmsServerSimulator`)
- **Dual Media**: Switch between **Ethernet** (TCP Port) and **Serial** (`COM` port with refresh, Baudrate `1200`–`115200`, Data Bits `8N1`/`8N2`/`8E1`/`8O1`/`7E1`/`7O1`).
- **Authentication**: Supports `Authentication.None` and `Authentication.Low` (LLS password).
- **Simulated COSEM Objects**:
  - `0.0.96.1.0.255` — Meter Serial Number (`Data`, Class 1)
  - `0.0.1.0.0.255` — Meter Clock (`Clock`, Class 8)
  - `1.0.1.8.0.255` — Active Energy Import +A (`Register`, Class 3)
  - `1.0.32.7.0.255` — Voltage L1 (`Register`, Class 3)
  - `1.0.31.7.0.255` — Current L1 (`Register`, Class 3)
  - `1.0.1.7.0.255` — Active Power +A (`Register`, Class 3)
- **Live Controls**: Manual raw value editing and 1-second auto-simulation toggle.

### DLMS Client (`DlmsClientApp`)
- **Dual Media**: Switch between **Ethernet** (`Host / IP` & `Port`) and **Serial** (`COM` port with refresh, Baudrate, Data Bits).
- **Operations**:
  - **Get Association View** (`0.0.40.0.0.255`)
  - **Read Selected** / **Read All Objects**
  - **Manual OBIS Read** by `ObjectType` (`Data`, `Register`, `Clock`) and attribute index
- **Communication Log**: Real-time hex TX/RX and status logging.

---

## Prerequisites

- Windows OS with **.NET Framework 4.7.2**
- **.NET SDK** (for building/publishing via `dotnet` CLI or the `.bat` scripts)

---

## Getting Started

1. Double-click **`run_orPublishServerApp.bat`**:
   - Choose **`1`** (**Build & Run**) to compile and launch the Server Simulator.
   - Choose **`2`** (**Publish x86**) to publish a 32-bit release build to `output/ServerApp/`.
2. Double-click **`run_orPublishClientApp.bat`**:
   - Choose **`1`** (**Build & Run**) to compile and launch the Client App.
   - Choose **`2`** (**Publish x86**) to publish a 32-bit release build to `output/ClientApp/`.
3. On the Server, select **Ethernet** (default port `4059`) or **Serial**, then click **Start Server**.
4. On the Client, match the media settings and click **Connect**, then use **Get Association View** and **Read All Objects**.
