// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGUpdateLandPacket : IMessage<DGUpdateLandPacket>
    {
        private static readonly MessageParser<DGUpdateLandPacket> _parser = new MessageParser<DGUpdateLandPacket>(() => new DGUpdateLandPacket());
        
        public static MessageParser<DGUpdateLandPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGUpdateLandPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TBuildingLand land_;
        public TBuildingLand Land
        {
            get { return land_; }
            set { land_ = value; }
        }

        public DGUpdateLandPacket Clone() { return new DGUpdateLandPacket(this); }

        public DGUpdateLandPacket(DGUpdateLandPacket other) : this()
        {
            land_ = other.land_;
        }

        public override bool Equals(object other) { return Equals(other as DGUpdateLandPacket); }
        
        public bool Equals(DGUpdateLandPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGUpdateLandPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
