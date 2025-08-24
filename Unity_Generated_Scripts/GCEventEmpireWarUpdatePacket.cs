// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCEventEmpireWarUpdatePacket : IMessage<GCEventEmpireWarUpdatePacket>
    {
        private static readonly MessageParser<GCEventEmpireWarUpdatePacket> _parser = new MessageParser<GCEventEmpireWarUpdatePacket>(() => new GCEventEmpireWarUpdatePacket());
        
        public static MessageParser<GCEventEmpireWarUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCEventEmpireWarUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        private uint kills_;
        public uint Kills
        {
            get { return kills_; }
            set { kills_ = value; }
        }

        private uint deaths_;
        public uint Deaths
        {
            get { return deaths_; }
            set { deaths_ = value; }
        }

        public GCEventEmpireWarUpdatePacket Clone() { return new GCEventEmpireWarUpdatePacket(this); }

        public GCEventEmpireWarUpdatePacket(GCEventEmpireWarUpdatePacket other) : this()
        {
            empire_ = other.empire_;
            kills_ = other.kills_;
            deaths_ = other.deaths_;
        }

        public override bool Equals(object other) { return Equals(other as GCEventEmpireWarUpdatePacket); }
        
        public bool Equals(GCEventEmpireWarUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCEventEmpireWarUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
