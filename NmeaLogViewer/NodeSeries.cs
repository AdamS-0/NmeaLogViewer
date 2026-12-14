/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 14.12.2026
 * Time: 19:06
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;

namespace NmeaLogViewer {
    public class NodeSeries {
        public List<float> DataX;
        public List<float> DataY;
        
        public DictionaryLite Dict = new DictionaryLite();
        
        public NodeSeries(ref List<float> dataX, ref List<float> dataY) {
            this.DataX = dataX;
            this.DataY = dataY;
        }
        
        public NodeSeries(ref List<float> dataX, ref List<float> dataY, ref DictionaryLite dict) {
            this.DataX = dataX;
            this.DataY = dataY;
            this.Dict = dict;
        }
    }
}
