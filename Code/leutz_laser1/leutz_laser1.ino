#include <SoftwareSerial.h>

double distance = 0;

SoftwareSerial mySerial(10, 11); // RX, TX

void setup()
{
  Serial.begin(9600);
  mySerial.begin(9600);
}

void loop()
{
  if (mySerial.available() >= 2)
  {
    int LSB = mySerial.read();

    if (bitRead(LSB, 0) == 0)
    {
      int MSB = mySerial.read();

      if (bitRead(MSB, 0) == 1)
      {
        distance = word(MSB, LSB) / 40.0; // distance in mm.
        Serial.println(distance);
        delay(20);
      }
    }
  }
}
