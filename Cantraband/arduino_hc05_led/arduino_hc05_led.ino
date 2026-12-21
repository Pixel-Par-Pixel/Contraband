#include <SoftwareSerial.h>

const byte LED_PIN = 7;
const byte BT_RX_PIN = 10;
const byte BT_TX_PIN = 11;
const byte CAPTEUR_PIN = A0;

const unsigned long DEBUG_INTERVAL_MS = 500;
unsigned long lastDebug = 0;

SoftwareSerial bluetooth(BT_RX_PIN, BT_TX_PIN); //pour utiliser un périphérique genre le bluethooth hc05 sur n'importe quel pin numérique

void sendState() {
  bluetooth.print(digitalRead(LED_PIN) ? "ON," : "OFF,");
  bluetooth.println(analogRead(CAPTEUR_PIN));
}

void setup() {
  pinMode(LED_PIN, OUTPUT);
  Serial.begin(9600);  // Moniteur serie USB, pour le debogage
  bluetooth.begin(9600);  // Vitesse de ce HC-05
}

void loop() {
  if (bluetooth.available()) {
    char c = bluetooth.read();
    if (c == '1') digitalWrite(LED_PIN, HIGH);
    if (c == '0') digitalWrite(LED_PIN, LOW);
    if (c == '1' || c == '0' || c == '?') sendState();
  }

  // Pas de delay() : il ralentirait la reponse aux commandes.
  if (millis() - lastDebug >= DEBUG_INTERVAL_MS) {
    lastDebug = millis();
    Serial.print("Lumiere : ");
    Serial.println(analogRead(CAPTEUR_PIN));
  }
}
