#include <ResponsiveAnalogRead.h>

const int pinX = A0;
const int pinY = A1;

ResponsiveAnalogRead analogX(pinX, true);
ResponsiveAnalogRead analogY(pinY, true);

void setup() {
  pinMode(pinX, INPUT);
  pinMode(pinY, INPUT);
  Serial.begin(9600);
}

void loop() {
  //int x = analogRead(pinX);
  //int y = analogRead(pinY);

  analogX.update();
  analogY.update();

  int x = analogX.getValue();
  int y = analogY.getValue();

  float fokX = 0.1275 * x - 68.582;
  float fokY = 0.1275 * y - 68.582;

  Serial.print(fokX);
  Serial.print("  ");
  Serial.println(fokY);

  delay(10);
}
