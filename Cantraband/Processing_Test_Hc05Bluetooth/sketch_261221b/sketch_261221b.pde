import processing.serial.*;

final int POLL_INTERVAL_MS = 50;    // Time between two requests
final int REPLY_TIMEOUT_MS = 500; 

Serial myPort;

volatile String ledStatus = "?";
volatile int lumiere = 0;           // Light sensor value, 0 to 1023
volatile boolean waitingReply = false;
volatile int lastReply = -10000;

char pendingCommand = '?';          // '1' = ON, '0' = OFF, '?' = just read the state
int lastRequest = 0;

void setup(){
  size(450, 500);
  printArray(Serial.list());
  myPort = new Serial(this, "COM5", 9600); // Starts the serial communication
  myPort.bufferUntil('\n'); // serialEvent() is called once per complete line
}

// Receives lines like "ON,523": LED state, light value
void serialEvent(Serial port){
  String line = port.readStringUntil('\n');
  if(line == null) return;
  String[] parts = split(line.trim(), ',');
  if(parts.length != 2) return;
  ledStatus = "LED: " + parts[0];
  lumiere = int(parts[1]);
  lastReply = millis();
  waitingReply = false;
}

// Sends one character at a time and waits for the reply before the next one
void pollArduino(){
  int elapsed = millis() - lastRequest;
  if(waitingReply && elapsed < REPLY_TIMEOUT_MS) return;
  if(elapsed < POLL_INTERVAL_MS) return;
  char command = pendingCommand;
  pendingCommand = '?';
  waitingReply = true;
  lastRequest = millis();
  myPort.write(command);
}

void draw(){
  pollArduino();

  background(237, 240, 241);
  drawButton(50, "Turn ON");
  drawButton(250, "Turn OFF");

  fill(33);
  textSize(24);
  text("Status:", 180, 200);
  textSize(16);
  text(millis() - lastReply < 2000 ? ledStatus : "Pas de reponse", 180, 240);

  textSize(24);
  text("Lumiere: " + lumiere, 50, 320);
  noFill();
  stroke(33);
  strokeWeight(1);
  rect(50, 340, 350, 30);
  noStroke();
  fill(240, 180, 40);
  rect(50, 340, map(lumiere, 0, 1023, 0, 350), 30);
}

boolean overButton(int x){
  return mouseX > x && mouseX < x + 150 && mouseY > 100 && mouseY < 150;
}

void drawButton(int x, String label){
  fill(20, 160, 133);
  // Red outline while the button is pressed
  if(mousePressed && overButton(x)){
    stroke(255, 0, 0);
    strokeWeight(2);
  } else {
    stroke(33);
    strokeWeight(1);
  }
  rect(x, 100, 150, 50, 10);
  fill(255);
  textSize(32);
  text(label, x + 8, 135);
}

void mousePressed(){
  if(overButton(50)) pendingCommand = '1';
  if(overButton(250)) pendingCommand = '0';
}
