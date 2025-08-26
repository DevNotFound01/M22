// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCDmgMeterPacket : IMessage<GCDmgMeterPacket>
    {
        private static readonly MessageParser<GCDmgMeterPacket> _parser = new MessageParser<GCDmgMeterPacket>(() => new GCDmgMeterPacket());
        
        public static MessageParser<GCDmgMeterPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCDmgMeterPacket() { OnConstruction(); }

        partial void OnConstruction();

        private int dmg_;
        public int Dmg
        {
            get { return dmg_; }
            set { dmg_ = value; }
        }

        private int vid_;
        public int Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public GCDmgMeterPacket Clone() { return new GCDmgMeterPacket(this); }

        public GCDmgMeterPacket(GCDmgMeterPacket other) : this()
        {
            dmg_ = other.dmg_;
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCDmgMeterPacket); }
        
        public bool Equals(GCDmgMeterPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCDmgMeterPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
