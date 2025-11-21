using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Earring.Model
{
    public static class Constants
    {
        // Верхняя часть
        public static readonly float MIN_INNER_RADIUS = 5.0f;    // r - внутренний радиус
        public static readonly float MAX_INNER_RADIUS = 15.0f;

        public static readonly float MIN_OUTHER_RADIUS = 10.0f;  // R - внешний радиус
        public static readonly float MAX_OUTHER_RADIUS = 25.0f;

        public static readonly float MIN_TOP_HEIGHT = 15.0f;     // h - высота верхней части
        public static readonly float MAX_TOP_HEIGHT = 40.0f;

        public static readonly float MIN_TOP_WIDTH = 8.0f;       // l - ширина верхней части
        public static readonly float MAX_TOP_WIDTH = 20.0f;

        public static readonly float MIN_TOP_LENGTH = 10.0f;     // k - длина верхней части
        public static readonly float MAX_TOP_LENGTH = 25.0f;
         
        // Основание
        public static readonly float MIN_BASE_HEIGHT = 5.0f;     // H - высота основания
        public static readonly float MAX_BASE_HEIGHT = 15.0f;

        public static readonly float MIN_BASE_WIDTH = 15.0f;     // L - ширина основания
        public static readonly float MAX_BASE_WIDTH = 30.0f;

        public static readonly float MIN_BASE_LENGTH = 25.0f;    // K - длина основания
        public static readonly float MAX_BASE_LENGTH = 60.0f;
    } 
}
