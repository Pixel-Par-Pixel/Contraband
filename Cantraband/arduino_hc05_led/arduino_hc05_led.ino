#include <SoftwareSerial.h>

const byte BT_RX_PIN = 10;
const byte BT_TX_PIN = 11;
const byte CAPTEUR_PINS[] = {A0, A1, A2};

const unsigned long DEBUG_INTERVAL_MS = 500;
unsigned long lastDebug = 0;

SoftwareSerial bluetooth(BT_RX_PIN, BT_TX_PIN); //pour utiliser un périphérique genre le bluethooth hc05 sur n'importe quel pin numérique

// Envoie la valeur de chaque capteur
void sendLumiere() {
  for (byte pin : CAPTEUR_PINS) {
    if (pin != CAPTEUR_PINS[0]) bluetooth.print(',');
    bluetooth.print(analogRead(pin));
  }
  bluetooth.println();
}

// pareil mais dans la console pour debug
void logLumiere() {
  Serial.print("Lumiere :");
  for (byte pin : CAPTEUR_PINS) {
    Serial.print(' ');
    Serial.print(analogRead(pin));
  }
  Serial.println();
}

void setup() {
  Serial.begin(9600);  // Moniteur serie USB, pour le debug
  bluetooth.begin(9600);  // Vitesse de ce HC-05
}

void loop() {
  if (bluetooth.available() && bluetooth.read() == '?') sendLumiere();

  // Pas de delay() : il ralentirait la reponse aux commandes.
  if (millis() - lastDebug >= DEBUG_INTERVAL_MS) {
    lastDebug = millis();
    logLumiere();
  }
}
