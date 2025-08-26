// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGMapLocationsPacket : IMessage<DGMapLocationsPacket>
    {
        private static readonly MessageParser<DGMapLocationsPacket> _parser = new MessageParser<DGMapLocationsPacket>(() => new DGMapLocationsPacket());
        
        public static MessageParser<DGMapLocationsPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGMapLocationsPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TMapLocation> maps_ = new Google.Protobuf.Collections.RepeatedField<TMapLocation>();
        public Google.Protobuf.Collections.RepeatedField<TMapLocation> Maps { get { return maps_; } }

        public DGMapLocationsPacket Clone() { return new DGMapLocationsPacket(this); }

        public DGMapLocationsPacket(DGMapLocationsPacket other) : this()
        {
            maps_.Add(other.maps_);
        }

        public override bool Equals(object other) { return Equals(other as DGMapLocationsPacket); }
        
        public bool Equals(DGMapLocationsPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGMapLocationsPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
