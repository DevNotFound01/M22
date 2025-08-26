// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TMapLocation : IMessage<TMapLocation>
    {
        private static readonly MessageParser<TMapLocation> _parser = new MessageParser<TMapLocation>(() => new TMapLocation());
        
        public static MessageParser<TMapLocation> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TMapLocation() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<uint> maps_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Maps { get { return maps_; } }

        private Google.Protobuf.ByteString host_name_;
        public Google.Protobuf.ByteString HostName
        {
            get { return host_name_; }
            set { host_name_ = value; }
        }

        private uint port_;
        public uint Port
        {
            get { return port_; }
            set { port_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        public TMapLocation Clone() { return new TMapLocation(this); }

        public TMapLocation(TMapLocation other) : this()
        {
            maps_.Add(other.maps_);
            host_name_ = other.host_name_;
            port_ = other.port_;
            channel_ = other.channel_;
        }

        public override bool Equals(object other) { return Equals(other as TMapLocation); }
        
        public bool Equals(TMapLocation other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TMapLocation other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
