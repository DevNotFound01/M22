// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCEventEmpireWarLoadPacket : IMessage<GCEventEmpireWarLoadPacket>
    {
        private static readonly MessageParser<GCEventEmpireWarLoadPacket> _parser = new MessageParser<GCEventEmpireWarLoadPacket>(() => new GCEventEmpireWarLoadPacket());
        
        public static MessageParser<GCEventEmpireWarLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCEventEmpireWarLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private int time_left_;
        public int TimeLeft
        {
            get { return time_left_; }
            set { time_left_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> kills_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Kills { get { return kills_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<int> deaths_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Deaths { get { return deaths_; } }

        public GCEventEmpireWarLoadPacket Clone() { return new GCEventEmpireWarLoadPacket(this); }

        public GCEventEmpireWarLoadPacket(GCEventEmpireWarLoadPacket other) : this()
        {
            time_left_ = other.time_left_;
            kills_.Add(other.kills_);
            deaths_.Add(other.deaths_);
        }

        public override bool Equals(object other) { return Equals(other as GCEventEmpireWarLoadPacket); }
        
        public bool Equals(GCEventEmpireWarLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCEventEmpireWarLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
