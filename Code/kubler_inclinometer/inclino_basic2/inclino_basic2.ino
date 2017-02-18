#include <ResponsiveAnalogRead.h>

const int pinX = A0;
const int pinY = A1;

ResponsiveAnalogRead analogX(pinX, true, 0.001);
ResponsiveAnalogRead analogY(pinY, true, 0.001);

void setup() {
  pinMode(pinX, INPUT);
  pinMode(pinY, INPUT);

  Serial.begin(9600);
}

void loop() {
  int x = analogRead(pinX);
  int y = analogRead(pinY);

  //analogX.update();
  //analogY.update();
  //int x = analogX.getValue();
  //int y = analogY.getValue();

  //float fokX = 0.1107 * x - 67.454;
  //float fokY = 0.1107 * y - 67.454;

  Serial.print(x);
  Serial.print(" ");
  Serial.println(y);
}
