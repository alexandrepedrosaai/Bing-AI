package mola
import("errors";"math")
// PolarStereographic maps latitude/longitude to approximate planar meters.
// R is the product-specific reference sphere radius; use official map metadata.
func PolarStereographic(latDeg,lonDeg,centralLonDeg,radius float64,north bool)(float64,float64,error){
 if latDeg< -90 || latDeg>90 || radius<=0 || math.IsNaN(radius) {return 0,0,errors.New("invalid coordinates or radius")}
 var lat=latDeg*math.Pi/180
 var sign=1.0;if !north { sign= -1 }
 theta:=(lonDeg-centralLonDeg)*math.Pi/180
 rho:=2*radius*math.Tan(math.Pi/4-sign*lat/2)
 return rho*math.Sin(theta),-sign*rho*math.Cos(theta),nil
}
// PixelForPolar converts projected meters into a row/column using metadata resolution.
func PixelForPolar(x,y,originX,originY,pixelMeters float64)(int,int,error){
 if pixelMeters<=0{return 0,0,errors.New("positive pixel size required")}
 return int(math.Floor((originY-y)/pixelMeters)),int(math.Floor((x-originX)/pixelMeters)),nil
}
